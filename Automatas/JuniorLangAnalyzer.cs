using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.Logging;
using Microsoft.Win32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Automatas
{
    public sealed class AnalysisResult
    {
        public IReadOnlyList<string> InvalidCharacters => _invalidCharacters;
        public IReadOnlyList<string> SemanticErrors => _semanticErrors;
        public string CleanedText { get; internal set; } = string.Empty;
        public string CleanedFilePath { get; internal set; } = string.Empty;

        private readonly List<string> _invalidCharacters = new();
        private readonly List<string> _semanticErrors = new();

        internal void AddInvalidCharacter(string msg) => _invalidCharacters.Add(msg);
        internal void AddSemanticError(string msg) => _semanticErrors.Add(msg);
        internal void AddSemanticErrors(IEnumerable<string> errors) => _semanticErrors.AddRange(errors);
    }

    public static class JuniorLangAnalyzer
    {
        private static readonly HashSet<char> AllowedAlphabet = BuildAllowedAlphabet();

        private static readonly HashSet<string> ReservedWords = new(StringComparer.Ordinal)
        {
            "sniff", "entero", "decimal", "flotante", "texto", "booleano", "caracter",
            "siJunior", "sinoJunior", "quierePollo", "salaChis",
            "persigue", "mueveCola", "verdadero", "falso"
        };

        private static readonly string[] ValidTypes =
            { "entero", "decimal", "flotante", "texto", "booleano", "caracter" };

        // Regex compilados: se crean una sola vez
        private static readonly Regex ValidIdentifierRegex =
            new(@"^[A-Za-z][A-Za-z0-9]*$", RegexOptions.Compiled);

        private static readonly Regex ProgramStartRegex =
            new(@"^JuniorCorre\s*¿", RegexOptions.Compiled);

        private static readonly Regex VarRegex =
            new(@"^sniff\s+(entero|decimal|flotante|texto|caracter|booleano)\s+[A-Za-z][A-Za-z0-9]*\s*=\s*.+°$", RegexOptions.Compiled);
        private static readonly Regex SalidaRegex =
            new(@"^salaChis\s+.+°$", RegexOptions.Compiled);
        private static readonly Regex EntradaRegex =
            new(@"^quierePollo\s+.+=>\s*[A-Za-z][A-Za-z0-9]*°$", RegexOptions.Compiled);
        private static readonly Regex IfRegex =
            new(@"^siJunior\s*\((.+)\)\s*¿$", RegexOptions.Compiled);
        private static readonly Regex ElseRegex =
            new(@"^sinoJunior\s*¿$", RegexOptions.Compiled);
        private static readonly Regex PersigueRegex =
            new(@"^persigue\s*\(.+°.+°.+\)$", RegexOptions.Compiled);
        private static readonly Regex MueveColaRegex =
            new(@"^mueveCola\s*\(.+\)$", RegexOptions.Compiled);
        private static readonly Regex NumericLiteralRegex =
            new(@"^-?\d+(\.\d+)?$", RegexOptions.Compiled);

        // ─────────────────────────────────────────────────────────
        // API pública
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Ejecuta validación de caracteres, limpieza de comentarios/tabs y
        /// verificación semántica de declaraciones. Escribe archivo limpio si
        /// <paramref name="originalFilePath"/> es válido.
        /// </summary>
        public static AnalysisResult AnalyzeAndClean(string text, string? originalFilePath = null)
        {
            ArgumentNullException.ThrowIfNull(text);

            var result = new AnalysisResult();

            ValidateCharacters(text, result);

            string cleaned = RemoveCommentsAndTabs(text);
            result.CleanedText = cleaned;

            TrySaveCleanedFile(cleaned, originalFilePath, result);

            var semanticErrors = VerifyDeclarations(cleaned);
            result.AddSemanticErrors(semanticErrors);

            return result;
        }

        public static List<string> SintaxErrors(string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            var errors = new List<string>();
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            int bloqueCount = 0;
            bool mainStarted = false;
            var declaredVars = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrEmpty(line) || line.StartsWith("*.*", StringComparison.Ordinal))
                    continue;

                if (!mainStarted)
                {
                    if (line == "JuniorCorre ¿")
                    {
                        mainStarted = true;
                        bloqueCount++;
                        continue;
                    }
                    errors.Add("El programa debe iniciar con 'JuniorCorre ¿'.");
                    break;
                }

                if (line == "¿") { bloqueCount++; continue; }

                if (line == "?")
                {
                    bloqueCount--;
                    if (bloqueCount < 0)
                        errors.Add($"ERROR - Línea {i + 1}: '?' sin apertura correspondiente.");
                    continue;
                }

                if (IfRegex.IsMatch(line))
                {
                    bloqueCount++;
                    var condition = IfRegex.Match(line).Groups[1].Value;
                    errors.AddRange(ValidateCondition(condition, i + 1, declaredVars));
                    continue;
                }
                if (VarRegex.IsMatch(line)) continue;

                if (ElseRegex.IsMatch(line)) { bloqueCount++; continue; }
                if (PersigueRegex.IsMatch(line) || MueveColaRegex.IsMatch(line)) continue;

                if (SalidaRegex.IsMatch(line) || EntradaRegex.IsMatch(line)) continue;

                // Instrucción desconocida: intenta dar sugerencia útil
                errors.AddRange(ClassifyUnknownLine(line, i + 1));
            }

            if (bloqueCount > 0)
                errors.Add("ERROR - hay bloques '¿' sin cerrar con '?'.");

            if (!text.TrimEnd().EndsWith('?'))
                errors.Add("ERROR - El programa debe finalizar con '?'.");

            return errors;
        }

        public static List<string> SemanticErrors(string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            var errors = new List<string>();
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            bool mainStarted = false;

            // Diccionario: nombre -> tipo declarado ("entero", "texto", etc.)
            var declaredVars = new Dictionary<string, string>(StringComparer.Ordinal);
            // Diccionario: nombre -> número de línea donde fue declarada
            var declaredAtLine = new Dictionary<string, int>(StringComparer.Ordinal);
            // Conjunto de variables que fueron usadas al menos una vez
            var usedVars = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrEmpty(line) || line.StartsWith("*.*", StringComparison.Ordinal))
                    continue;

                if (!mainStarted)
                {
                    if (line == "JuniorCorre ¿") { mainStarted = true; }
                    continue;
                }

                if (line is "¿" or "?") continue;

                // ── 1. DECLARACIÓN: sniff tipo nombre = valor° ──────────────
                if (line.StartsWith("sniff", StringComparison.Ordinal))
                {
                    ProcessDeclaration(line, i + 1, declaredVars, errors);

                    var tokens = Tokenize(line);
                    // Registrar línea de declaración para el warning de no-uso
                    if (tokens.Count >= 3)
                        declaredAtLine.TryAdd(tokens[2], i + 1);
                    // El valor de inicialización puede referenciar otra variable → marcarla como usada
                    if (tokens.Count >= 5)
                    {
                        foreach (var t in tokens.Skip(4).TakeWhile(t => t != "°"))
                            if (ValidIdentifierRegex.IsMatch(t) && !ReservedWords.Contains(t))
                                usedVars.Add(t);
                    }
                    continue;
                }

                // ── 2. REASIGNACIÓN: nombre = valor° ────────────────────────
                if (IsAssignment(line))
                {
                    ValidateAssignment(line, i + 1, declaredVars, errors);
                    var tokens = Tokenize(line);
                    // La variable que se reasigna cuenta como "usada"
                    if (tokens.Count >= 1) usedVars.Add(tokens[0]);
                    // Las variables en el valor también
                    foreach (var t in tokens.Skip(2).TakeWhile(t => t != "°"))
                        if (ValidIdentifierRegex.IsMatch(t) && !ReservedWords.Contains(t))
                            usedVars.Add(t);
                    continue;
                }

                // ── 3. siJunior (condición) ¿ ───────────────────────────────
                if (IfRegex.IsMatch(line))
                {
                    string condition = IfRegex.Match(line).Groups[1].Value;
                    ValidateConditionTypes(condition, i + 1, declaredVars, errors);
                    // Marcar variables de la condición como usadas
                    foreach (var t in Tokenize(condition))
                        if (ValidIdentifierRegex.IsMatch(t) && !ReservedWords.Contains(t))
                            usedVars.Add(t);
                    continue;
                }

                // ── 4. salaChis expresión° ──────────────────────────────────
                if (SalidaRegex.IsMatch(line))
                {
                    string content = ExtractSalidaContent(line);
                    ValidateExpressionVars(content, i + 1, declaredVars, errors);
                    foreach (var t in Tokenize(content))
                        if (ValidIdentifierRegex.IsMatch(t) && !ReservedWords.Contains(t))
                            usedVars.Add(t);
                    continue;
                }

                // ── 5. quierePollo "msg" => variable° ───────────────────────
                if (EntradaRegex.IsMatch(line))
                {
                    ValidateEntradaVar(line, i + 1, declaredVars, errors);
                    // La variable destino de quierePollo se considera "usada"
                    int arrowIdx = line.IndexOf("=>", StringComparison.Ordinal);
                    if (arrowIdx >= 0)
                    {
                        string dest = line[(arrowIdx + 2)..].Replace("°", "").Trim();
                        if (ValidIdentifierRegex.IsMatch(dest))
                            usedVars.Add(dest);
                    }
                    continue;
                }
            }

            // ── 6. Warnings: variables declaradas pero nunca usadas ─────────
            foreach (var kvp in declaredAtLine)
            {
                if (!usedVars.Contains(kvp.Key))
                    errors.Add($"WARNING - Línea {kvp.Value}: La variable '{kvp.Key}' ha sido declarada pero no usada.");
            }

            return errors;
        }

        // ─────────────────────────────────────────────────────────
        // Helpers privados
        // ─────────────────────────────────────────────────────────

        private static void ValidateCharacters(string text, AnalysisResult result)
        {
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (!AllowedAlphabet.Contains(ch))
                    result.AddInvalidCharacter($"Posición: {i}\t\tCaracter inválido '{ch}'");
            }
        }

        private static void TrySaveCleanedFile(string cleaned, string? originalFilePath, AnalysisResult result)
        {
            if (string.IsNullOrWhiteSpace(originalFilePath))
                return;

            try
            {
                string folder = Path.GetDirectoryName(originalFilePath)
                                ?? Environment.CurrentDirectory;
                string baseName = Path.GetFileNameWithoutExtension(originalFilePath)
                                  ?? "JuniorLang";
                string newPath = Path.Combine(folder, baseName + "_cleaned.txt");

                File.WriteAllText(newPath, cleaned, Encoding.UTF8);
                result.CleanedFilePath = newPath;
            }
            catch (Exception ex)
            {
                // Error no crítico: se registra para diagnóstico pero no interrumpe el flujo
                result.AddSemanticError($"No se pudo escribir archivo limpio: {ex.Message}");
            }
        }

        private static string RemoveCommentsAndTabs(string text)
        {
            var sb = new StringBuilder(text.Length);
            bool inString = false;
            bool inComment = false;
            // const string CommentToken = "*.*";

            for (int i = 0; i < text.Length; i++)
            {
                if (!inString && i + 2 < text.Length &&
                    text[i] == '*' && text[i + 1] == '.' && text[i + 2] == '*')
                {
                    inComment = !inComment;
                    i += 2;
                    continue;
                }

                if (inComment) continue;

                char c = text[i];

                if (c == '"')
                {
                    inString = !inString;
                    sb.Append(c);
                    continue;
                }

                if (c == '\t') continue;

                sb.Append(c);
            }

            return sb.ToString();
        }

        private static List<string> VerifyDeclarations(string cleanedText)
        {
            var errors = new List<string>();
            var tokens = Tokenize(cleanedText);
            var declared = new HashSet<string>(StringComparer.Ordinal);
            var scopeStack = new Stack<HashSet<string>>();
            scopeStack.Push(new HashSet<string>(StringComparer.Ordinal));
            int blockDepth = 0;

            for (int i = 0; i < tokens.Count; i++)
            {
                string t = tokens[i];

                if (t == "¿")
                {
                    scopeStack.Push(new HashSet<string>(StringComparer.Ordinal));
                    blockDepth++;
                    continue;
                }

                if (t == "?")
                {
                    if (scopeStack.Count > 1) scopeStack.Pop();
                    blockDepth--;
                    continue;
                }

                if (string.Equals(t, "sniff", StringComparison.Ordinal))
                {
                    i = ProcessDeclaration(tokens, i, scopeStack, declared, errors);
                    continue;
                }

                // Tipo usado sin 'sniff'
                if (ValidTypes.Contains(t) && (i == 0 || tokens[i - 1] != "sniff"))
                {
                    errors.Add($"Error de sintaxis: tipo '{t}' usado sin palabra reservada 'sniff'.");
                    continue;
                }

                // Uso de identificador
                if (ValidIdentifierRegex.IsMatch(t) && !ReservedWords.Contains(t))
                {
                    bool isDeclarationName = i > 1 &&
                        string.Equals(tokens[i - 1], "sniff", StringComparison.Ordinal);

                    if (!isDeclarationName && !IsDeclaredInScope(t, scopeStack, declared))
                    {
                        errors.Add($"Uso de variable '{t}' sin declarar (o fuera de alcance).");
                    }
                }
            }

            if (blockDepth > 0)
                errors.Add($"Error de estructura: faltan {blockDepth} bloque(s) '¿' por cerrar con '?'.");
            else if (blockDepth < 0)
                errors.Add($"Error de estructura: hay {Math.Abs(blockDepth)} bloque(s) '?' sin apertura correspondiente '¿'.");

            if (!ProgramStartRegex.IsMatch(cleanedText.TrimStart()))
                errors.Add("Error: El programa debe iniciar con 'JuniorCorre ¿'.");

            if (!cleanedText.TrimEnd().EndsWith('?'))
                errors.Add("Error: El programa debe finalizar con '?' que cierre el bloque principal.");

            return new List<string>(new HashSet<string>(errors)); // eliminar duplicados
        }

        private static int ProcessDeclaration(
            List<string> tokens, int i,
            Stack<HashSet<string>> scopeStack,
            HashSet<string> declared,
            List<string> errors)
        {
            if (i + 1 >= tokens.Count)
            {
                errors.Add($"Declaración 'sniff' incompleta (falta tipo) cerca de token index {i}");
                return i;
            }

            string tipo = tokens[i + 1];

            if (!ValidTypes.Contains(tipo))
            {
                errors.Add($"Error: tipo de variable inválido '{tipo}'. Tipos válidos: {string.Join(", ", ValidTypes)}");
                return i;
            }

            if (i + 2 >= tokens.Count)
            {
                errors.Add($"Declaración 'sniff' incompleta (falta nombre) cerca de token index {i}");
                return i;
            }

            string nombre = tokens[i + 2];

            if (!ValidIdentifierRegex.IsMatch(nombre))
                errors.Add($"ERROR - Nombre de variable inválido '{nombre}' (debe empezar con letra y no contener ñ).");
            else if (ReservedWords.Contains(nombre))
                errors.Add($"ERROR - Nombre de variable '{nombre}' no puede ser palabra reservada.");
            else if (declared.Contains(nombre))
                errors.Add($"ERROR - Variable '{nombre}' ya fue declarada previamente.");
            else
            {
                scopeStack.Peek().Add(nombre);
                declared.Add(nombre);
            }

            // Avanzar hasta el fin de instrucción '°'
            int j = i + 3;
            while (j < tokens.Count && tokens[j] != "°") j++;
            return j;
        }

        private static bool IsDeclaredInScope(
            string name,
            Stack<HashSet<string>> scopeStack,
            HashSet<string> declared)
        {
            if (declared.Contains(name)) return true;
            foreach (var scope in scopeStack)
                if (scope.Contains(name)) return true;
            return false;
        }

        private static List<string> ClassifyUnknownLine(string line, int lineNumber)
        {
            var errors = new List<string>();
            var tokens = Tokenize(line);
            if (tokens.Count == 0) return errors;

            string first = tokens[0];

            if (!line.EndsWith('°'))
            {
                errors.Add($"ERROR - Línea {lineNumber}: Se esperaba terminar con '°'.");
                return errors;
            }

            var knownFirstTokenErrors = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["sniff"] = $"ERROR - Línea {lineNumber}: Declaración inválida. Uso: sniff <tipo> <nombre> = <valor>°",
                ["salaChis"] = $"ERROR - Línea {lineNumber}: Uso incorrecto de 'salaChis'. Ejemplo: salaChis \"mensaje\"°",
                ["quierePollo"] = $"ERROR - Línea {lineNumber}: Uso incorrecto de 'quierePollo'. Ejemplo: quierePollo \"msg\" => var°",
                ["persigue"] = $"ERROR - Línea {lineNumber}: Ciclo 'persigue' mal formado.",
                ["mueveCola"] = $"ERROR - Línea {lineNumber}: Ciclo 'mueveCola' mal formado.",
            };

            if (knownFirstTokenErrors.TryGetValue(first, out string? knownError))
            {
                errors.Add(knownError);
                return errors;
            }

            if (ValidTypes.Contains(first))
            {
                errors.Add($"ERROR - Línea {lineNumber}: El tipo '{first}' no puede usarse sin 'sniff'.");
                return errors;
            }

            foreach (var reserved in ReservedWords)
            {
                if (IsSimilar(first, reserved))
                {
                    errors.Add($"ERROR - Línea {lineNumber}: '{first}' no reconocido. ¿Quisiste decir '{reserved}'?");
                    return errors;
                }
            }

            errors.Add($"ERROR - Línea {lineNumber}: Instrucción desconocida '{first}'.");
            return errors;
        }

        private static List<string> ValidateCondition(
            string condition, int line, HashSet<string> declaredVars)
        {
            var errors = new List<string>();

            string[] operators = { "==", "!=", ">=", "<=", ">", "<" };
            string? op = operators.FirstOrDefault(condition.Contains);

            if (op is null)
            {
                errors.Add($"ERROR - Línea {line}: Condición inválida. Debe usar un operador de comparación (==, !=, >, <, >=, <=).");
                return errors;
            }

            var parts = condition.Split(op);
            if (parts.Length != 2)
            {
                errors.Add($"ERROR - Línea {line}: Condición mal formada.");
                return errors;
            }

            string left = parts[0].Trim();
            string right = parts[1].Trim();

            if (!ValidIdentifierRegex.IsMatch(left))
                errors.Add($"ERROR - Línea {line}: '{left}' no es una variable válida.");

            bool validRight = Regex.IsMatch(right, "^\".*\"$")
                           || NumericLiteralRegex.IsMatch(right)
                           || right is "verdadero" or "falso"
                           || declaredVars.Contains(right);

            if (!validRight)
                errors.Add($"ERROR - Línea {line}: Valor inválido '{right}' en la condición.");

            return errors;
        }

        private static List<string> Tokenize(string text)
        {
            var tokens = new List<string>();
            int i = 0;

            while (i < text.Length)
            {
                char c = text[i];

                if (char.IsWhiteSpace(c)) { i++; continue; }

                if (c == '"')
                {
                    var sb = new StringBuilder();
                    sb.Append(c);
                    i++;
                    while (i < text.Length)
                    {
                        char cc = text[i++];
                        sb.Append(cc);
                        if (cc == '"') break;
                    }
                    tokens.Add(sb.ToString());
                    continue;
                }

                if (i + 1 < text.Length)
                {
                    string two = string.Create(2, (text[i], text[i + 1]), (span, t) =>
                    {
                        span[0] = t.Item1;
                        span[1] = t.Item2;
                    });

                    if (two is "=>" or ">=" or "<=" or "==" or "!=" or "&&" or "||")
                    {
                        tokens.Add(two);
                        i += 2;
                        continue;
                    }
                }

                if ("°¿?()+-*/%^<>=!%,;".Contains(c))
                {
                    tokens.Add(c.ToString());
                    i++;
                    continue;
                }

                if (char.IsLetter(c))
                {
                    var sb = new StringBuilder();
                    while (i < text.Length && char.IsLetterOrDigit(text[i]))
                        sb.Append(text[i++]);
                    tokens.Add(sb.ToString());
                    continue;
                }

                if (char.IsDigit(c) || (c == '-' && i + 1 < text.Length && char.IsDigit(text[i + 1])))
                {
                    var sb = new StringBuilder();
                    sb.Append(text[i++]);
                    while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '.'))
                        sb.Append(text[i++]);
                    tokens.Add(sb.ToString());
                    continue;
                }

                tokens.Add(c.ToString());
                i++;
            }

            return tokens;
        }

        private static HashSet<char> BuildAllowedAlphabet()
        {
            var set = new HashSet<char>();
            for (char c = 'A'; c <= 'Z'; c++) set.Add(c);
            for (char c = 'a'; c <= 'z'; c++) set.Add(c);
            for (char c = '0'; c <= '9'; c++) set.Add(c);

            char[] symbols =
            {
                '°','¿','?','=','>','"','+','-','*','/','%','^','!','&','|',
                '(',')',',','.', ' ',':',';','[',']','{','}','\\','<','\''
            };
            foreach (char s in symbols) set.Add(s);

            set.Add('\t');
            set.Add('\r');
            set.Add('\n');
            return set;
        }

        private static Regex BuildDeclarationRegex() =>
            new(@"^sniff\s+(entero|decimal|flotante|texto|booleano|caracter)\s+[A-Za-z][A-Za-z0-9]*",
                RegexOptions.Compiled);

        private static bool IsSimilar(string a, string b)
        {
            if (Math.Abs(a.Length - b.Length) > 2) return false;
            int matches = 0;
            int minLen = Math.Min(a.Length, b.Length);
            for (int i = 0; i < minLen; i++)
                if (a[i] == b[i]) matches++;
            return matches >= minLen - 1;
        }

        // ─── Helpers de SemanticErrors ────────────────────────────────────────────────

        /// <summary>Registra la variable en el diccionario y valida que el valor inicial sea del tipo correcto.</summary>
        private static void ProcessDeclaration(
            string line, int lineNum,
            Dictionary<string, string> declaredVars,
            List<string> errors)
        {
            var tokens = Tokenize(line);
            // tokens: [sniff, tipo, nombre, =, valor..., °]
            if (tokens.Count < 5) return; // ya detectado por SintaxErrors

            string tipo = tokens[1];
            string nombre = tokens[2];
            // El valor empieza en tokens[4] hasta antes del °
            string valor = string.Join(" ", tokens.Skip(4).TakeWhile(t => t != "°")).Trim();

            // Registrar (si ya existe, SintaxErrors ya reportó duplicado)
            if (!declaredVars.ContainsKey(nombre))
                declaredVars[nombre] = tipo;

            // Verificar que el literal asignado sea compatible con el tipo declarado
            if (!IsValueCompatibleWithType(valor, tipo, declaredVars))
                errors.Add($"ERROR - Línea {lineNum}: Tipo incompatible en declaración de '{nombre}'. " +
                           $"Se esperaba un valor de tipo '{tipo}', pero se asignó '{valor}'.");
        }

        /// <summary>Detecta si la línea es una reasignación simple: identificador = expr°</summary>
        private static bool IsAssignment(string line)
        {
            // Patrón: <ident> = <algo>°
            // No debe iniciar con sniff, siJunior, etc.
            return AssignmentRegex.IsMatch(line);
        }

        private static readonly Regex AssignmentRegex =
            new(@"^[A-Za-z][A-Za-z0-9]*\s*=\s*.+°$", RegexOptions.Compiled);

        /// <summary>Valida reasignación: variable debe estar declarada y el nuevo valor ser compatible.</summary>
        private static void ValidateAssignment(
            string line, int lineNum,
            Dictionary<string, string> declaredVars,
            List<string> errors)
        {
            var tokens = Tokenize(line);
            // tokens: [nombre, =, valor..., °]
            if (tokens.Count < 3) return;

            string nombre = tokens[0];
            string valor = string.Join(" ", tokens.Skip(2).TakeWhile(t => t != "°")).Trim();

            // ¿Variable declarada?
            if (!declaredVars.TryGetValue(nombre, out string? tipo))
            {
                errors.Add($"ERROR - Línea {lineNum}: La variable '{nombre}' no ha sido declarada.");
                return;
            }

            // ¿El nuevo valor es compatible con el tipo original?
            if (!IsValueCompatibleWithType(valor, tipo, declaredVars))
                errors.Add($"ERROR - Línea {lineNum}: Tipo incompatible al reasignar '{nombre}' (tipo '{tipo}'). " +
                           $"El valor '{valor}' no corresponde a ese tipo.");
        }

        /// <summary>Valida variables usadas en la condición de siJunior.</summary>
        private static void ValidateConditionTypes(
            string condition, int lineNum,
            Dictionary<string, string> declaredVars,
            List<string> errors)
        {
            string[] compOperators = { "==", "!=", ">=", "<=", ">", "<" };
            string? op = compOperators.FirstOrDefault(condition.Contains);
            if (op is null) return; // SintaxErrors ya lo reporta

            var parts = condition.Split(op, 2);
            if (parts.Length != 2) return;

            string left = parts[0].Trim();
            string right = parts[1].Trim();

            // Verificar que la variable izquierda esté declarada
            if (ValidIdentifierRegex.IsMatch(left))
            {
                if (!declaredVars.TryGetValue(left, out string? tipoLeft))
                {
                    errors.Add($"ERROR - Línea {lineNum}: La variable '{left}' usada en la condición no ha sido declarada.");
                    return;
                }

                // Verificar compatibilidad de tipos en la comparación
                if (!IsValueCompatibleWithType(right, tipoLeft, declaredVars))
                    errors.Add($"ERROR - Línea {lineNum}: Comparación de tipos incompatibles. " +
                               $"'{left}' es de tipo '{tipoLeft}' pero se compara con '{right}'.");
            }
        }

        /// <summary>Verifica que los identificadores usados en salaChis estén declarados.</summary>
        private static void ValidateExpressionVars(
            string expression, int lineNum,
            Dictionary<string, string> declaredVars,
            List<string> errors)
        {
            // Extraer todos los tokens identificadores de la expresión
            var tokens = Tokenize(expression);
            foreach (var token in tokens)
            {
                if (!ValidIdentifierRegex.IsMatch(token)) continue;
                if (ReservedWords.Contains(token)) continue;

                if (!declaredVars.ContainsKey(token))
                    errors.Add($"ERROR - Línea {lineNum}: La variable '{token}' usada en 'salaChis' no ha sido declarada.");
            }
        }

        /// <summary>Verifica que la variable destino de quierePollo esté declarada.</summary>
        private static void ValidateEntradaVar(
            string line, int lineNum,
            Dictionary<string, string> declaredVars,
            List<string> errors)
        {
            // quierePollo "msg" => varName°
            int arrowIndex = line.IndexOf("=>", StringComparison.Ordinal);
            if (arrowIndex < 0) return;

            string afterArrow = line[(arrowIndex + 2)..].Replace("°", "").Trim();

            if (!ValidIdentifierRegex.IsMatch(afterArrow))
            {
                errors.Add($"ERROR - Línea {lineNum}: Destino inválido en 'quierePollo': '{afterArrow}'.");
                return;
            }

            if (!declaredVars.ContainsKey(afterArrow))
                errors.Add($"ERROR - Línea {lineNum}: La variable '{afterArrow}' usada en 'quierePollo' no ha sido declarada.");
        }

        /// <summary>Extrae el contenido de salaChis quitando la keyword y el terminador.</summary>
        private static string ExtractSalidaContent(string line) =>
            line["salaChis".Length..].Replace("°", "").Trim();

        /// <summary>
        /// Comprueba si un literal (o referencia a variable) es compatible con el tipo declarado.
        /// Solo verifica literales directos; si el valor es otra variable, comprueba que tenga el mismo tipo.
        /// </summary>
        private static bool IsValueCompatibleWithType(
            string value, string tipo,
            Dictionary<string, string> declaredVars)
        {
            // Si el valor es otra variable, comparar tipos
            if (ValidIdentifierRegex.IsMatch(value) && !ReservedWords.Contains(value))
            {
                if (declaredVars.TryGetValue(value, out string? otherTipo))
                    return string.Equals(tipo, otherTipo, StringComparison.Ordinal);
                return true; // variable no declarada → SintaxErrors ya lo reporta
            }

            return tipo switch
            {
                "entero" => Regex.IsMatch(value, @"^-?\d+$"),
                "decimal" => Regex.IsMatch(value, @"^-?\d+\.\d+$"),
                "flotante" => Regex.IsMatch(value, @"^-?\d+\.\d+f$"),
                "texto" => value.StartsWith('"') && value.EndsWith('"'),
                "caracter" => Regex.IsMatch(value, @"^'[^']'$"),
                "booleano" => value is "verdadero" or "falso",
                _ => true
            };
        }
    }
}

