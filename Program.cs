using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace AventureCodeuse
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            JeuAventureCodeuse jeu = new JeuAventureCodeuse();
            jeu.Demarrer();
        }
    }

    class JeuAventureCodeuse
    {
        private string nomJoueur = "";
        private int niveau = 1;
        private int etoiles = 0;
        private List<string> competencesApprises = new List<string>();

        public void Demarrer()
        {
            AfficherTitre();
            Introduction();
            
            bool continuerJeu = true;
            while (continuerJeu && niveau <= 5)
            {
                switch (niveau)
                {
                    case 1:
                        NiveauVariables();
                        break;
                    case 2:
                        NiveauConditions();
                        break;
                    case 3:
                        NiveauBoucles();
                        break;
                    case 4:
                        NiveauListes();
                        break;
                    case 5:
                        NiveauFonctions();
                        break;
                }
                
                if (niveau <= 5)
                {
                    AfficherProgression();
                }
            }
            
            Conclusion();
        }

        private void AfficherTitre()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
    ╔═══════════════════════════════════════════════════════╗
    ║     🌟  L'AVENTURE DE LA CODEUSE  🌟                 ║
    ║          Apprends à programmer en C#                  ║
    ╚═══════════════════════════════════════════════════════╝
            ");
            Console.ResetColor();
            Pause(1);
        }

        private void Introduction()
        {
            EcrireLentement("\n👋 Bienvenue dans le royaume magique du Code !\n", ConsoleColor.Yellow);
            Console.Write("\n💫 Comment t'appelles-tu, jeune aventurière ? ");
            nomJoueur = Console.ReadLine() ?? "Aventurière";
            
            EcrireLentement($"\n🎉 Enchantée {nomJoueur} !", ConsoleColor.Green);
            EcrireLentement("\n📖 Dans cette aventure, tu vas PROGRAMMER pour de vrai !", ConsoleColor.White);
            EcrireLentement("\n✨ Tu vas écrire du code C# et voir ta magie prendre vie !\n", ConsoleColor.White);
            
            Console.WriteLine("\nAppuie sur une touche pour commencer ton aventure...");
            Console.ReadKey();
        }

        private void NiveauVariables()
        {
            Console.Clear();
            AfficherBanniere("NIVEAU 1 : Les Variables - Programme ta potion !");
            
            EcrireLentement("\n📦 Les variables stockent des informations.", ConsoleColor.Cyan);
            Console.WriteLine("\n💡 Syntaxe : int nomVariable = valeur;");
            Console.WriteLine("   Exemple : int age = 10;");
            
            Console.WriteLine("\n\n--- 🎯 DÉFI DE PROGRAMMATION ---");
            EcrireLentement("\n🧪 Crée une potion magique en programmant !", ConsoleColor.Yellow);
            
            Console.WriteLine("\n📝 Tu dois écrire du code pour :");
            Console.WriteLine("   1. Créer une variable 'rosee' avec un nombre");
            Console.WriteLine("   2. Créer une variable 'menthe' avec un nombre");
            Console.WriteLine("   3. Calculer le total");
            
            Console.WriteLine("\n--- Commence à coder ! ---");
            
            // L'enfant crée la première variable
            Console.Write("\n🔹 Écris : int rosee = ");
            int rosee = LireNombre();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Variable créée : int rosee = {rosee};");
            Console.ResetColor();
            
            // L'enfant crée la deuxième variable
            Console.Write("\n🔹 Écris : int menthe = ");
            int menthe = LireNombre();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Variable créée : int menthe = {menthe};");
            Console.ResetColor();
            
            // L'enfant doit calculer
            Console.WriteLine("\n🤔 RÉFLEXION : Comment calculer le total ?");
            Console.WriteLine("   Pour additionner, on utilise l'opérateur +");
            Console.Write("\n🔹 Quelle est la réponse de : rosee + menthe = ");
            int reponseTotal = LireNombre();
            int bonneReponse = rosee + menthe;
            
            if (reponseTotal == bonneReponse)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"🎉 CORRECT ! {rosee} + {menthe} = {bonneReponse}");
                Console.WriteLine($"\n💻 En C# : int total = rosee + menthe;");
                Console.WriteLine($"           int total = {rosee} + {menthe};");
                Console.WriteLine($"           int total = {bonneReponse};");
                etoiles += 3;
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Pas tout à fait... {rosee} + {menthe} = {bonneReponse}");
                Console.ResetColor();
                etoiles += 1;
            }
            
            Console.WriteLine("\n✨ Tu viens de programmer tes premières variables !");
            
            competencesApprises.Add("Déclaration de variables");
            competencesApprises.Add("Type int");
            competencesApprises.Add("Opérateur +");
            
            niveau++;
            Console.WriteLine("\n\nAppuie sur une touche pour continuer...");
            Console.ReadKey();
        }

        private void NiveauConditions()
        {
            Console.Clear();
            AfficherBanniere("NIVEAU 2 : Les Conditions - Programme tes décisions !");
            
            EcrireLentement("\n🚪 Les conditions permettent au programme de faire des choix.", ConsoleColor.Cyan);
            Console.WriteLine("\n💡 Syntaxe :");
            Console.WriteLine("   if (condition) { ... }");
            Console.WriteLine("   else { ... }");
            
            Console.WriteLine("\n\n--- 🎯 DÉFI DE PROGRAMMATION ---");
            EcrireLentement("\n🏰 Un dragon garde un trésor. Programme une vérification d'âge !", ConsoleColor.Yellow);
            
            Console.Write("\n🔹 Entre l'âge du héros : ");
            int age = LireNombre();
            
            Console.WriteLine($"\n✓ Variable créée : int age = {age};");
            
            Console.WriteLine("\n🤔 RÉFLEXION : Écris la condition");
            Console.WriteLine("   Le héros peut combattre si age >= 10");
            Console.WriteLine("\n📝 Complète le code :");
            Console.WriteLine("   if (age >= ...) ");
            Console.Write("   Quelle valeur dois-tu mettre ? ");
            
            int valeurCondition = LireNombre();
            
            if (valeurCondition == 10)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ CORRECT ! if (age >= 10)");
                Console.ResetColor();
                
                Console.WriteLine("\n💻 Exécution du code :");
                Console.WriteLine($"   if ({age} >= 10)");
                
                if (age >= 10)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("   → La condition est VRAIE (true)");
                    Console.WriteLine("   → On entre dans le if { }");
                    Console.WriteLine("\n🗡️ Le héros peut combattre le dragon !");
                    Console.ResetColor();
                    etoiles += 3;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("   → La condition est FAUSSE (false)");
                    Console.WriteLine("   → On va dans le else { }");
                    Console.WriteLine("\n🛡️ Le héros est trop jeune pour combattre.");
                    Console.ResetColor();
                    etoiles += 2;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n❌ Pas tout à fait... La bonne réponse est 10");
                Console.ResetColor();
                etoiles += 1;
            }
            
            Console.WriteLine("\n🎓 Tu comprends maintenant comment les programmes prennent des décisions !");
            
            competencesApprises.Add("Structure if/else");
            competencesApprises.Add("Opérateur >=");
            competencesApprises.Add("Booléens (true/false)");
            
            niveau++;
            Console.WriteLine("\n\nAppuie sur une touche pour continuer...");
            Console.ReadKey();
        }

        private void NiveauBoucles()
        {
            Console.Clear();
            AfficherBanniere("NIVEAU 3 : Les Boucles - Programme la répétition !");
            
            EcrireLentement("\n🔁 Les boucles répètent des actions automatiquement.", ConsoleColor.Cyan);
            Console.WriteLine("\n💡 Syntaxe :");
            Console.WriteLine("   for (int i = début; i < fin; i++)");
            Console.WriteLine("   {");
            Console.WriteLine("       // Code à répéter");
            Console.WriteLine("   }");
            
            Console.WriteLine("\n\n--- 🎯 DÉFI DE PROGRAMMATION ---");
            EcrireLentement("\n🌸 Programme une boucle pour compter des fleurs !", ConsoleColor.Yellow);
            
            Console.WriteLine("\n📝 Tu veux afficher : Fleur 1, Fleur 2, Fleur 3...");
            
            Console.Write("\n🔹 Combien de fleurs (choisir entre 3 et 8) ? ");
            int nombreFleurs = LireNombre();
            if (nombreFleurs < 3) nombreFleurs = 3;
            if (nombreFleurs > 8) nombreFleurs = 8;
            
            Console.WriteLine($"\n✓ Variable : int nombreFleurs = {nombreFleurs};");
            
            Console.WriteLine("\n🤔 RÉFLEXION : Écris la boucle");
            Console.WriteLine("   for (int i = 1; i < ???; i++)");
            Console.WriteLine($"\n   On veut aller de 1 à {nombreFleurs}");
            Console.Write("   La condition doit être : i <= ");
            
            int conditionBoucle = LireNombre();
            
            if (conditionBoucle == nombreFleurs)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ CORRECT ! for (int i = 1; i <= {nombreFleurs}; i++)");
                Console.ResetColor();
                
                Console.WriteLine("\n💻 Exécution de la boucle :");
                EcrireLentement("   Étape par étape...\n", ConsoleColor.Cyan);
                
                for (int i = 1; i <= nombreFleurs; i++)
                {
                    Console.WriteLine($"   Tour {i} : i = {i}");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"   → Affiche : 🌸 Fleur {i}");
                    Console.ResetColor();
                    Thread.Sleep(400);
                    
                    if (i == 3 && nombreFleurs > 3)
                    {
                        EcrireLentement("   ... (boucle continue)\n", ConsoleColor.Gray);
                    }
                }
                
                Console.WriteLine($"\n   Fin : i = {nombreFleurs + 1}");
                Console.WriteLine($"   → {nombreFleurs + 1} <= {nombreFleurs} est FAUX");
                Console.WriteLine("   → La boucle s'arrête");
                
                etoiles += 4;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ Pas tout à fait... La bonne réponse est {nombreFleurs}");
                Console.WriteLine("   Sinon la boucle ne va pas jusqu'à la fin !");
                Console.ResetColor();
                etoiles += 1;
            }
            
            Console.WriteLine("\n🎓 Tu viens de programmer ta première boucle !");
            
            competencesApprises.Add("Boucle for");
            competencesApprises.Add("Variable de boucle (i)");
            competencesApprises.Add("Incrémentation (i++)");
            
            niveau++;
            Console.WriteLine("\n\nAppuie sur une touche pour continuer...");
            Console.ReadKey();
        }

        private void NiveauListes()
        {
            Console.Clear();
            AfficherBanniere("NIVEAU 4 : Les Listes - Gère plusieurs données !");
            
            EcrireLentement("\n🎒 Les listes stockent plusieurs éléments ensemble.", ConsoleColor.Cyan);
            Console.WriteLine("\n💡 Syntaxe :");
            Console.WriteLine("   List<string> maListe = new List<string>();");
            Console.WriteLine("   maListe.Add(\"élément\");");
            
            Console.WriteLine("\n\n--- 🎯 DÉFI DE PROGRAMMATION ---");
            EcrireLentement("\n💎 Crée un inventaire de trésors avec du code !", ConsoleColor.Yellow);
            
            Console.WriteLine("\n📝 Étape 1 : Créer une liste vide");
            Console.WriteLine("   List<string> tresors = new List<string>();");
            Console.WriteLine("\n✓ Liste créée !");
            
            List<string> tresors = new List<string>();
            string[] tresorsDisponibles = { "Épée", "Bouclier", "Potion", "Diamant", "Clé" };
            
            Console.WriteLine("\n📝 Étape 2 : Ajouter des éléments");
            Console.WriteLine("\n🏺 Trésors disponibles :");
            for (int i = 0; i < tresorsDisponibles.Length; i++)
            {
                Console.WriteLine($"   {i + 1}. {tresorsDisponibles[i]}");
            }
            
            Console.Write("\n🔹 Choisis 3 trésors (entre les numéros séparés par des espaces) : ");
            string choix = Console.ReadLine() ?? "";
            string[] numeros = choix.Split(' ');
            
            Console.WriteLine("\n💻 Exécution du code :");
            int ajoutsReussis = 0;
            
            foreach (string num in numeros)
            {
                if (int.TryParse(num, out int index) && index >= 1 && index <= tresorsDisponibles.Length)
                {
                    string tresor = tresorsDisponibles[index - 1];
                    tresors.Add(tresor);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"   tresors.Add(\"{tresor}\");");
                    Console.WriteLine($"   ✓ {tresor} ajouté !");
                    Console.ResetColor();
                    ajoutsReussis++;
                    Thread.Sleep(300);
                }
            }
            
            if (ajoutsReussis > 0)
            {
                Console.WriteLine("\n🤔 RÉFLEXION : Combien d'éléments dans la liste ?");
                Console.Write("   tresors.Count = ");
                int reponseCount = LireNombre();
                
                if (reponseCount == tresors.Count)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✓ CORRECT ! tresors.Count = {tresors.Count}");
                    Console.ResetColor();
                    etoiles += 3;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\n❌ Non, tresors.Count = {tresors.Count}");
                    Console.ResetColor();
                    etoiles += 1;
                }
                
                Console.WriteLine("\n📋 Affichage de la liste :");
                Console.WriteLine("   for (int i = 0; i < tresors.Count; i++)");
                Console.WriteLine("   {");
                for (int i = 0; i < tresors.Count; i++)
                {
                    Console.WriteLine($"      Console.WriteLine(tresors[{i}]); // {tresors[i]}");
                }
                Console.WriteLine("   }");
            }
            
            Console.WriteLine("\n🎓 Tu sais maintenant gérer des collections de données !");
            
            competencesApprises.Add("List<T>");
            competencesApprises.Add("Méthode Add()");
            competencesApprises.Add("Propriété Count");
            
            niveau++;
            Console.WriteLine("\n\nAppuie sur une touche pour continuer...");
            Console.ReadKey();
        }

        private void NiveauFonctions()
        {
            Console.Clear();
            AfficherBanniere("NIVEAU 5 : Les Fonctions - Crée tes propres commandes !");
            
            EcrireLentement("\n🪄 Les fonctions sont des blocs de code réutilisables.", ConsoleColor.Cyan);
            Console.WriteLine("\n💡 Syntaxe :");
            Console.WriteLine("   type NomFonction(paramètres)");
            Console.WriteLine("   {");
            Console.WriteLine("       // Code");
            Console.WriteLine("       return résultat;");
            Console.WriteLine("   }");
            
            Console.WriteLine("\n\n--- 🎯 DÉFI DE PROGRAMMATION ---");
            EcrireLentement("\n⚡ Crée une fonction qui calcule la puissance d'un sort !", ConsoleColor.Yellow);
            
            Console.WriteLine("\n📝 Définition de la fonction :");
            Console.WriteLine("   int CalculerPuissance(int niveau, int magie)");
            Console.WriteLine("   {");
            Console.WriteLine("       int puissance = niveau * magie;");
            Console.WriteLine("       return puissance;");
            Console.WriteLine("   }");
            
            Console.Write("\n🔹 Entre le niveau du mage (1-10) : ");
            int niveauMage = LireNombre();
            if (niveauMage < 1) niveauMage = 1;
            if (niveauMage > 10) niveauMage = 10;
            
            Console.Write("🔹 Entre la magie du sort (1-10) : ");
            int magie = LireNombre();
            if (magie < 1) magie = 1;
            if (magie > 10) magie = 10;
            
            Console.WriteLine("\n🤔 RÉFLEXION : Calcule la puissance");
            Console.WriteLine($"   CalculerPuissance({niveauMage}, {magie})");
            Console.WriteLine("   {");
            Console.WriteLine($"       puissance = {niveauMage} * {magie}");
            Console.WriteLine("       puissance = ???");
            Console.WriteLine("   }");
            
            Console.Write("\n🔹 Quelle est la valeur de puissance ? ");
            int reponsePuissance = LireNombre();
            int bonnePuissance = niveauMage * magie;
            
            if (reponsePuissance == bonnePuissance)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ CORRECT ! {niveauMage} * {magie} = {bonnePuissance}");
                Console.WriteLine($"\n💻 La fonction retourne : {bonnePuissance}");
                Console.ResetColor();
                
                Console.WriteLine("\n📞 Appel de la fonction :");
                Console.WriteLine($"   int resultat = CalculerPuissance({niveauMage}, {magie});");
                Console.WriteLine($"   // resultat = {bonnePuissance}");
                
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n⚡ Ton sort a une puissance de {bonnePuissance} !");
                Console.ResetColor();
                
                etoiles += 5;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ Pas tout à fait... {niveauMage} * {magie} = {bonnePuissance}");
                Console.ResetColor();
                etoiles += 2;
            }
            
            Console.WriteLine("\n🎓 Les fonctions sont la base de la programmation !");
            Console.WriteLine("   → Elles réutilisent du code");
            Console.WriteLine("   → Elles rendent le code plus clair");
            Console.WriteLine("   → Elles facilitent les tests");
            
            competencesApprises.Add("Déclaration de fonction");
            competencesApprises.Add("Paramètres");
            competencesApprises.Add("Return");
            
            niveau++;
            Console.WriteLine("\n\nAppuie sur une touche pour voir ton diplôme...");
            Console.ReadKey();
        }

        private void Conclusion()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"
    ╔═══════════════════════════════════════════════════════╗
    ║               🏆 FÉLICITATIONS ! 🏆                   ║
    ║                                                       ║
    ║        Tu es maintenant une VRAIE CODEUSE !           ║
    ╚═══════════════════════════════════════════════════════╝
            ");
            Console.ResetColor();
            
            Console.WriteLine($"\n👑 Bravo {nomJoueur} !");
            Console.WriteLine($"🌟 Score total : {etoiles} étoiles !");
            
            Console.WriteLine("\n💻 Compétences de programmation maîtrisées :");
            foreach (string competence in competencesApprises)
            {
                Console.WriteLine($"   ✅ {competence}");
            }
            
            Console.WriteLine("\n🎓 Tu sais maintenant :");
            Console.WriteLine("   • Créer des variables et faire des calculs");
            Console.WriteLine("   • Utiliser des conditions pour prendre des décisions");
            Console.WriteLine("   • Écrire des boucles pour répéter du code");
            Console.WriteLine("   • Gérer des listes de données");
            Console.WriteLine("   • Créer tes propres fonctions réutilisables");
            
            Console.WriteLine("\n🚀 Prochaines étapes :");
            Console.WriteLine("   1. Modifie ce programme et ajoute tes propres idées");
            Console.WriteLine("   2. Crée un petit jeu de devinettes");
            Console.WriteLine("   3. Apprends les classes et l'orienté objet");
            Console.WriteLine("   4. Explore d'autres types : double, bool, char...");
            
            Console.WriteLine("\n💡 Tu n'as plus peur du code : tu COMPRENDS comment ça fonctionne !");
            Console.WriteLine("\n🎮 Continue à pratiquer et tu deviendras une experte !");
            
            Console.WriteLine("\n\nAppuie sur une touche pour terminer...");
            Console.ReadKey();
        }

        // Méthodes utilitaires
        private void AfficherBanniere(string titre)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  {titre.PadRight(54)}║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        private void EcrireLentement(string texte, ConsoleColor couleur)
        {
            Console.ForegroundColor = couleur;
            foreach (char c in texte)
            {
                Console.Write(c);
                Thread.Sleep(20);
            }
            Console.ResetColor();
        }

        private void Pause(int secondes)
        {
            Thread.Sleep(secondes * 1000);
        }

        private int LireNombre()
        {
            int resultat;
            while (!int.TryParse(Console.ReadLine(), out resultat))
            {
                Console.Write("❌ Entre un nombre valide : ");
            }
            return resultat;
        }

        private void AfficherProgression()
        {
            Console.WriteLine("\n\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"📊 PROGRESSION : Niveau {niveau}/5 complété");
            Console.WriteLine($"⭐ Étoiles : {etoiles}");
            Console.ResetColor();
            Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");
            Console.WriteLine("\nAppuie sur une touche pour commencer ton aventure...");
            Console.ReadKey();
        }
    }
}
