// <copyright file="MiscHelper.cs" company="None">
// Copyright (c) None. All rights reserved.
// </copyright>

namespace Launcher
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text.RegularExpressions;

    /// <summary>
    ///     A helper class containing misc functions.
    /// </summary>
    public static class MiscHelper
    {
        private const string FixedNameFileName = "exe_name.txt";

        /// <summary>
        ///     Name for the GameHelper copy: the first line of <c>exe_name.txt</c> next to the
        ///     launcher when present and valid (letters, digits, space, '_' or '-'), otherwise a random name.
        /// </summary>
        /// <returns>executable name without extension.</returns>
        public static string GetExecutableName()
        {
            try
            {
                var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
                var file = Path.Join(dir, FixedNameFileName);
                if (File.Exists(file))
                {
                    var name = File.ReadLines(file).FirstOrDefault()?.Trim() ?? string.Empty;
                    if (Regex.IsMatch(name, "^[A-Za-z0-9_][A-Za-z0-9_ -]{0,63}$") &&
                        !name.Equals("GameHelper", StringComparison.OrdinalIgnoreCase) &&
                        !name.Equals("Launcher", StringComparison.OrdinalIgnoreCase))
                    {
                        return name;
                    }

                    Console.WriteLine($"Ignoring invalid name in {FixedNameFileName}: '{name}'");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not read {FixedNameFileName}: {ex.Message}");
            }

            return GenerateRandomString();
        }

        /// <summary>
        ///     Utility function that returns randomly generated string.
        /// </summary>
        /// <returns>randomly generated string.</returns>
        public static string GenerateRandomString()
        {
            //more common letters!
            const string characters = "qwertyuiopasdfghjklzxcvbnm" + "eioadfc";
            var random = new Random();

            char GetRandomCharacter()
            {
                return characters[random.Next(0, characters.Length)];
            }

            string GetWord()
            {
                return char.ToUpperInvariant(GetRandomCharacter()) +
                       new string(Enumerable.Range(0, random.Next(5, 10))
                                            .Select(_ => GetRandomCharacter())
                                            .ToArray());
            }

            return string.Join(' ', Enumerable.Range(0, random.Next(1, 4)).Select(_ => GetWord()));
        }
    }
}
