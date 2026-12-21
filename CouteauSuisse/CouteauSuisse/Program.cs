/******************************************************************************
** Couteau Suisse  Program.cs                                                **
**                                                                           **
** Lieu      : ETML - section informatique                                   **
** Auteur    : Romain Augusto                                                **
** Date      : 13.11.2026                                                    **
**                                                                           **
** Modifications                                                             **
**   Auteur  :                                                               **
**   Version : X.X                                                           **
**   Date    :                                                               **
**   Raisons :                                                               **
**                                                                           **
**                                                                           **
******************************************************************************/

/******************************************************************************
** DESCRIPTION                                                               **
** Application console qui regroupe plusieurs outils informatique            **     
** comme de la convertion de texte, etc.                            	     **
**                                                                           **
******************************************************************************/

/******************************************************************************
** NOTIONS DE BASE                                                           **
**                                                                           **
** Qu'est-ce que le code Morse ?                                             **
** Le Morse est un système qui utilise des points et des tirets pour         **
** représenter des lettres et des chiffres.                                  **
**                                                                           **
** Pourquoi coder l'information ?                                            **
** Pour représenter et transmettre des informations sous une autre forme     **
**                                                                           **
** Qu'est-ce qu'une base numérique (décimal, binaire, octal, hexadécimal) ?  **
** Une base numérique, c’est une façon d’écrire les nombres. Elle détermine  **               
** quels chiffres ou symboles on peut utiliser  et ce que vaut chaque        **
** chiffre ou symbole selon sa place dans le nombre                          **
**                                                                           **                                                                    
** Pourquoi représenter un nombre dans une autre base ?                      **
** Ça dépend de ce qu’on veut en faire. Par exemple, les ordinateurs         **
** utilisent le binaire, et l’hexadécimal permet d’écrire les mêmes nombres  **
** en plus court. La valeur reste la même, c’est juste la façon de l’écrire  **
** qui change.                                                               **
******************************************************************************/

namespace CouteauSuisse
{
    internal class Program
    {
        // ── Dictionnaire du Morse
        static Dictionary<char, string> morse = new Dictionary<char, string>()
        {
            {'A', ".-"}, {'B', "-..."}, {'C', "-.-."},
            {'D', "-.."}, {'E', "."}, {'F', "..-."},
            {'G', "--."}, {'H', "...."}, {'I', ".."},
            {'J', ".---"}, {'K', "-.-"}, {'L', ".-.."},
            {'M', "--"}, {'N', "-."}, {'O', "---"},
            {'P', ".--."}, {'Q', "--.-"}, {'R', ".-."},
            {'S', "..."}, {'T', "-"}, {'U', "..-"},
            {'V', "...-"}, {'W', ".--"}, {'X', "-..-"},
            {'Y', "-.--"}, {'Z', "--.."},
            {'0', "-----"}, {'1', ".----"},
            {'2', "..---"}, {'3', "...--"},
            {'4', "....-"}, {'5', "....."},
            {'6', "-...."}, {'7', "--..."},
            {'8', "---.."}, {'9', "----."},
            {' ', "/"}
        };

        // ── Dictionnaire de correspondance 
        static Dictionary<char, int> correspondance = new Dictionary<char, int>()
        {
            {'A', 10}, {'B', 11}, 
            {'C', 12}, {'D', 13}, 
            {'E', 14}, {'F', 15}
        };

        // ── Programme principal
        static void Main(string[] args)
        {
            // ── Paramètre de la console
            Console.Title = "Couteau Suisse";   // Titre de la fenêtre

            // ── Déclaration des variables     
            bool isRun = true;                  // Défini si le programme tourne

            // ── Programme
            while (isRun)
            {
                // ── Déclaration des variables qui doivent se rénitialiser 
                bool isValide = false;          // Défini si l'entrée utilisateur est valide
                int intChoice = -1;             // Choix de l'outil par défaut de l'utilisateur
                int intConvertChoice = 0;       // Choix de la convertion par défaut de l'utilisateur

                // ── Initialisation
                Console.Clear();                // Nettoyage de la console

                // ── Message d'accueil
                Console.WriteLine("========== Bienvenue - Couteau Suisse ==========");
                Console.WriteLine("Le Couteau Suisse est un programme console qui sert d'outils. \nIl possède plusieurs outils comme un couteau Suisse.\n" +
                    "Ces outils sont principalement accée sur le chiffrement, morse, etc.\n");

                // ── Menu d'accueil
                Console.WriteLine("=== Couteau Suisse ===");
                Console.WriteLine("1. Texte -> Morse");
                Console.WriteLine("2. Morse -> Texte");
                Console.WriteLine("3. Conversion de bases");
                Console.WriteLine("4. (à venir)");
                Console.WriteLine("0. Quitter");

                // ── Tant que l'entrée n'est pas valide, le choix est redemandé
                while (!isValide)
                {
                    Console.Write("\nVotre choix : ");
                    string inputChoice = Console.ReadLine() ?? "";

                    bool isNumber = int.TryParse(inputChoice, out intChoice);

                    // Si c'est un nombre et que ce nombre est entre 0 et 4 (compris)
                    if (isNumber && intChoice >= 0 && intChoice <= 4)
                    {
                        isValide = true;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[ERREUR] Saissie invalide, séléctionnez un nombre entre 0 et 4\n");
                        Console.ResetColor();
                    }
                }

                // ── Redirection des choix
                switch (intChoice)
                {
                    // ── Quitter
                    case 0:
                        Console.WriteLine("\nMerci d'avoir utilisé le Couteau Suisse !");
                        isRun = false;
                        break;

                    // ── Texte -> Morse
                    case 1:
                        ConvertTextToMorse();
                        break;

                    // ── Morse -> Texte
                    case 2:
                        ConvertMorseToText();
                        break;

                    // ── Conversion de base
                    case 3:
                        // ── Outils disponnible 
                        Console.WriteLine("\n=== Conversion de bases ===");
                        Console.WriteLine("1. Décimal -> Binaire");
                        Console.WriteLine("2. Binaire -> Décimal");
                        Console.WriteLine("3. Décimal -> Octal");
                        Console.WriteLine("4. Octal -> Décimal");
                        Console.WriteLine("5. Binaire -> Octal");
                        Console.WriteLine("6. Octal -> Binaire");
                        Console.WriteLine("7. Décimal -> Hexadécimal");
                        Console.WriteLine("8. Hexadécimal -> Décimal");
                        Console.WriteLine("0. Quitter");

                        // ── Tant que l'entrée n'est pas valide, le choix est redemandé
                        while (true)
                        {
                            Console.Write("\nVotre choix : ");
                            string inputChoice = Console.ReadLine() ?? "";

                            bool isNumber = int.TryParse(inputChoice, out intConvertChoice);

                            // Si c'est un nombre et que ce nombre est entre 0 et 8 (compris)
                            if (isNumber && intConvertChoice >= 0 && intConvertChoice <= 8)
                            {
                                break;
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("[ERREUR] Saissie invalide, séléctionnez un nombre entre 0 et 8\n");
                                Console.ResetColor();
                            }
                        }

                        // ── Redirection des choix
                        switch (intConvertChoice)
                        {
                            // ── Quitter
                            case 0:
                                Console.WriteLine("\nMerci d'avoir utilisé le Couteau Suisse !");
                                isRun = false;
                                break;

                            // ── Décimal -> Binaire
                            case 1:
                                string resultConvertDecimalInBinary = ConvertDecimalInBinary();
                                Console.WriteLine("Résultat : " + resultConvertDecimalInBinary);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;

                            // ── Binaire -> Décimal
                            case 2:
                                int resultConvertBinaryInDecimal = ConvertBinaryInDecimal();
                                Console.WriteLine("Résultat : " + resultConvertBinaryInDecimal);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;

                            // ── Décimal -> Octal
                            case 3:
                                string resultConvertDecimalInOctal = ConvertDecimalInOctal();
                                Console.WriteLine("Résultat : " + resultConvertDecimalInOctal);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;

                            // ── Octal -> Décimal
                            case 4:
                                int resultConvertOctalInDecimal = ConvertOctalInDecimal();
                                Console.WriteLine("Résultat : " + resultConvertOctalInDecimal);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;

                            // ── Binaire -> Octal
                            case 5:
                                string resultConvertBinaryInOctal = ConvertBinaryInOctal();
                                Console.WriteLine("Résultat : " + resultConvertBinaryInOctal);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;

                            // ── Octal -> Binaire
                            case 6:
                                string resultConvertOctalInBinary = ConvertOctalInBinary();
                                Console.WriteLine("Résultat : " + resultConvertOctalInBinary);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;

                            // ── Décimal -> Hexadécimal
                            case 7:
                                string resultConvertDecimalInHexadecimal = ConvertDecimalInHexadecimal();
                                Console.WriteLine("Résultat : " + resultConvertDecimalInHexadecimal);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;

                            // ── Hexadécimal -> Décimal
                            case 8:
                                int resultConvertHexadecimalInDecimal = ConvertHexadecimalInDecimal();
                                Console.WriteLine("Résultat : " + resultConvertHexadecimalInDecimal);

                                Console.Write("\nAppuyez sur une touche pour retourner au menu ...");
                                Console.ReadKey(true);
                                break;
                        }
                        break;

                    // ── A venir 
                    case 4:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n[AVERTISSEMENT] Option disponnible prochainement\n");
                        Console.ResetColor();
                        break;
                }
            } 
        }

        /// <summary>
        /// Méthode qui permet de convertir 
        /// du texte en morse
        /// </summary>
        static void ConvertTextToMorse()
        {
            string strInputText = "";
            string strResult = "";
            bool isValide = false;

            // ── Tant que l'entrée n'est pas correct on re demande 
            while (!isValide)
            {
                Console.WriteLine("\n=== Texte -> Morse ===");
                Console.Write("Entrez un texte (lettres A-Z, chiffres) : ");
                strInputText = Console.ReadLine() ?? "";

                // ── Si l'entrée est vide
                if (String.IsNullOrWhiteSpace(strInputText))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n[ERREUR] L'entrée ne doit pas être vide");
                    Console.ResetColor();
                }
                else
                {
                    isValide = true;
                }
            }

            // ── Convertion de l'entrée en majuscule
            strInputText = strInputText.ToUpper();

            // ── Parcours chaque caractère
            foreach (char caractere in strInputText)
            {
                if (morse.ContainsKey(caractere))
                {
                    if (strResult != "")
                    {
                        strResult = strResult + " ";
                    }

                    strResult = strResult + morse[caractere];
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n[AVERTISSEMENT] Le caractère : '" + caractere + "', n'est pas pris en charge");
                    Console.ResetColor();
                }
            }

            // ── Affichage de la convertion
            Console.WriteLine("\nRésultat en Morse : " + strResult);

            Console.Write("\nAppuyez sur une touche pour retourner au menu ...\n\n");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Méthode qui permet de convertir du 
        /// morse en texte
        /// </summary>
        static void ConvertMorseToText()
        {
            string strInputText = "";
            string strResult = "";
            bool isValide = false;

            // ── Tant que l'entrée n'est pas correct on re demande 
            while (!isValide)
            {
                Console.WriteLine("\n=== Morse -> Texte ===");
                Console.Write("Entrez du Morse : ");
                strInputText = Console.ReadLine() ?? "";

                // ── Si l'entrée est vide
                if (String.IsNullOrWhiteSpace(strInputText))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n[ERREUR] L'entrée ne doit pas être vide");
                    Console.ResetColor();
                }
                else
                {
                    isValide = true;

                    foreach(char caractere in strInputText)
                    {
                        if (caractere != '.' && caractere != '-' && caractere != ' ' && caractere != '/')
                        {
                            isValide = false;
                        }
                    }

                    if (isValide == false)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n[ERREUR] Morse invalide");
                        Console.ResetColor();
                    }
                }
            }

            // ── Séparer le Morse
            string[] codes = strInputText.Split(' ');

            // ── Parcours chaque caractère
            foreach (string strCode in codes)
            {
                if (strCode == "/")
                {
                    strResult = strResult + " ";
                }
                else if (strCode != "")
                {
                    bool isFind = false;

                    foreach(char charLetter in morse.Keys)
                    {
                        if (morse[charLetter] == strCode)
                        {
                            strResult = strResult + charLetter;
                            isFind = true;
                        }
                    }

                    if (isFind == false)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n[AVERTISSEMENT] Code Morse inconnu : " + strCode);
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }

            // ── Affichage de la convertion
            Console.WriteLine("\nRésultat en texte : " + strResult);

            Console.Write("\nAppuyez sur une touche pour retourner au menu ...\n\n");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Méthode qui permet de convertir
        /// une valeur decimal en binaire 
        /// </summary>
        /// <returns></returns>
        static string ConvertDecimalInBinary()
        {
            List<int> listRest = new List<int>();
            string strResult = "";

            int intInputNumber = int.Parse(InputIsNumberType("décimal"));

            if (intInputNumber == 0)
            {
                listRest.Add(0);
            }
            else
            {
                while (intInputNumber > 0)
                {
                    int intRest = intInputNumber % 2;
                    listRest.Add(intRest);
                    intInputNumber /= 2;
                }
            }

            for (int i = listRest.Count - 1; i >= 0; i--)
            {
                strResult = strResult + listRest[i];
            }

            return strResult;
        }

        /// <summary>
        /// Méthode qui permet de convertir 
        /// une valeur binaire en decimal
        /// </summary>
        /// <returns></returns>
        static int ConvertBinaryInDecimal()
        {
            List<int> listRest = new List<int>();
            string strInputNumber = InputIsNumberType("Binaire");
            int intCompteur = 1;

            // Lire le nombre de droite à gauche.
            for (int i = strInputNumber.Length - 1; i >= 0; i--)
            {
                if (strInputNumber[i] == '1')
                {
                    listRest.Add(intCompteur);
                }

                intCompteur = intCompteur * 2;
            }

            int intResult = listRest.Sum();
            return intResult;
        }

        /// <summary>
        /// Méthode qui permet de convertir 
        /// une valeur octal en decimal
        /// </summary>
        /// <returns></returns>
        static int ConvertOctalInDecimal()
        {
            while (true)
            {
                Console.Write("\nNombre octal : ");
                string strInputNumber = Console.ReadLine() ?? "";
                bool isValide = strInputNumber != "";
                long lngCompteur = 1;
                long lngResult = 0;

                // Lie le nombre de droite à gauche
                for (int i = strInputNumber.Length - 1; i >= 0; i--)
                {
                    if (strInputNumber[i] < '0' || strInputNumber[i] > '7')
                    {
                        isValide = false;
                        break;
                    }

                    int intChiffre = strInputNumber[i] - '0';
                    lngResult = lngResult + intChiffre * lngCompteur;

                    if (lngResult > int.MaxValue)
                    {
                        isValide = false;
                        break;
                    }

                    if (lngCompteur <= int.MaxValue)
                    {
                        lngCompteur = lngCompteur * 8;
                    }
                }

                if (isValide)
                {
                    return (int)lngResult;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERREUR] L'entrée doit être un nombre octal");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Méthode qui permet de convertir
        /// une valeur decimal en octal
        /// </summary>
        /// <returns></returns>
        static string ConvertDecimalInOctal()
        {
            List<int> listRest = new List<int>();
            string strResult = "";

            int intInputNumber = int.Parse(InputIsNumberType("décimal"));
          
            while (intInputNumber > 0)
            {
                int intRest = intInputNumber % 8;
                listRest.Add(intRest);
                intInputNumber /= 8;
            }
            

            for (int i = listRest.Count - 1; i >= 0; i--)
            {
                strResult = strResult + listRest[i];
            }

            return strResult;
        }

        /// <summary>
        /// Méthode qui permet de convertir 
        /// une valeur decimal en hexadecimal
        /// </summary>
        /// <returns></returns>
        static string ConvertDecimalInHexadecimal()
        {
            List<int> listRest = new List<int>();
            string strResult = "";

            int intInputNumber = int.Parse(InputIsNumberType("décimal"));

            while (intInputNumber > 0)
            {
                int intRest = intInputNumber % 16;
                listRest.Add(intRest);
                intInputNumber /= 16;
            }

            for (int i = listRest.Count - 1; i >= 0; i--)
            {
                int reste = listRest[i];

                if (reste < 10)
                {
                    strResult += reste;
                }
                else
                {
                    foreach (char lettre in correspondance.Keys)
                    {
                        if (correspondance[lettre] == reste)
                        {
                            strResult += lettre;
                            break;
                        }
                    }
                }
            }

            return strResult;
        }

        /// <summary>
        /// Méthode qui permet de convertir 
        /// une valeur octal en binaire
        /// </summary>
        /// <returns></returns>
        static string ConvertOctalInBinary()
        {
            while (true)
            {
                Console.Write("\nNombre octal : ");
                string strInputNumber = Console.ReadLine() ?? "";
                string strResult = "";
                bool isValide = strInputNumber != "";

                foreach (char caractere in strInputNumber)
                {
                    if (caractere < '0' || caractere > '7')
                    {
                        isValide = false;
                        break;
                    }

                    int intChiffre = caractere - '0';

                    // Convertir chaque chiffre octal en trois bits
                    for (int intCompteur = 4; intCompteur > 0; intCompteur /= 2)
                    {
                        int intBit = (intChiffre / intCompteur) % 2;

                        if (intBit != 0 || strResult != "")
                        {
                            strResult = strResult + intBit;
                        }
                    }
                }

                if (isValide)
                {
                    if (strResult == "")
                    {
                        return "0";
                    }

                    return strResult;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERREUR] L'entrée n'est pas un nombre octal");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Méthode qui permet de convertir 
        /// une valeur hexadeciaml en decimal
        /// </summary>
        /// <returns></returns>
        static int ConvertHexadecimalInDecimal()
        {
            while (true)
            {
                Console.Write("\nNombre hexadécimal : ");
                string strInputNumber = Console.ReadLine() ?? "";
                bool isValide = strInputNumber != "";
                long lngCompteur = 1;
                long lngResult = 0;

                for (int i = strInputNumber.Length - 1; i >= 0; i--)
                {
                    char caractere = strInputNumber[i];
                    int intChiffre = 0;

                    if (caractere >= 'a' && caractere <= 'f')
                    {
                        caractere = (char)(caractere - 'a' + 'A');
                    }

                    if (caractere >= '0' && caractere <= '9')
                    {
                        intChiffre = caractere - '0';
                    }
                    else if (caractere >= 'A' && caractere <= 'F')
                    {
                        intChiffre = correspondance[caractere];
                    }
                    else
                    {
                        isValide = false;
                        break;
                    }

                    lngResult = lngResult + intChiffre * lngCompteur;

                    if (lngResult > int.MaxValue)
                    {
                        isValide = false;
                        break;
                    }

                    if (lngCompteur <= int.MaxValue)
                    {
                        lngCompteur = lngCompteur * 16;
                    }
                }

                if (isValide)
                {
                    return (int)lngResult;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERREUR] L'entrée doit être un nombre hexadécimal entre 0 et 7FFFFFFF");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Méthode qui permet de convertir
        /// une valeur binaire en valeur octal
        /// </summary>
        /// <returns></returns>
        static string ConvertBinaryInOctal()
        {
            List<int> listRestDecimal = new List<int>();
            string strInputNumber = InputIsNumberType("Binaire");
            int intCompteur = 1;

            // Lire le nombre de droite à gauche.
            for (int i = strInputNumber.Length - 1; i >= 0; i--)
            {
                if (strInputNumber[i] == '1')
                {
                    listRestDecimal.Add(intCompteur);
                }

                intCompteur = intCompteur * 2;
            }

            int intDecimalResult = listRestDecimal.Sum();


            List<int> listRestOctal = new List<int>();
            string strResult = "";

            while (intDecimalResult > 0)
            {
                int intRest = intDecimalResult % 8;
                listRestOctal.Add(intRest);
                intDecimalResult /= 8;
            }


            for (int i = listRestOctal.Count - 1; i >= 0; i--)
            {
                strResult = strResult + listRestOctal[i];
            }

            return strResult;
        }

        /// <summary>
        /// Méthode qui permet d'inverser 
        /// des chiffres 
        /// </summary>
        /// <param name="nombre"></param>
        /// <returns></returns>
        public static int InverseChiffres(int nombre)
        {
            int resultat = 0;
            while (nombre > 0)
            {
                resultat = resultat * 10 + nombre % 10;
                nombre /= 10;
            }
            return resultat;
        }

        /// <summary>
        /// Méthode qui permet de vérifier 
        /// si l'entrée est du bon type
        /// </summary>
        /// <param name="strTypeNumber"></param>
        /// <returns></returns>
        static string InputIsNumberType(string strTypeNumber)
        {
            int intConvertNumber = 0;

            while (true)
            {
                Console.Write("\nNombre " + strTypeNumber + " : ");
                string inputNumber = Console.ReadLine() ?? "";

                if (strTypeNumber == "Binaire")
                {
                    inputNumber = inputNumber.Replace(" ", "");
                }

                if (!int.TryParse(inputNumber, out intConvertNumber))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n[ERREUR] L'entrée doit être un nombre entier");
                    Console.ResetColor();
                    continue;
                }

                if (intConvertNumber < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n[ERREUR] L'entrée doit être un nombre positif");
                    Console.ResetColor();
                    continue;
                }

                inputNumber = inputNumber.TrimStart('0');

                if (inputNumber == "")
                {
                    return "0";
                }

                if (strTypeNumber == "Binaire")
                {
                    bool isValide = true;

                    foreach (char c in inputNumber)
                    {
                        if (c >= '0' && c <= '1')
                        {
                            continue;
                        }

                        isValide = false;
                        break;
                    }

                    if (!isValide)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n[ERREUR] L'entrée n'est pas un nombre binaire");
                        Console.ResetColor();
                        continue;
                    }

                    inputNumber = inputNumber.TrimStart('0');

                    if (inputNumber == "")
                    {
                        return "0";
                    }
                }

                return inputNumber;
            }
        }
    }
}
