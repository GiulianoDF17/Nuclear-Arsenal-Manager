using System.Collections.Generic;
using System.Threading;

namespace Nuclear_Arsenal_Manager_program
{
    public static class SecurityQuestions
    {
        // English (same as the database) -> { French, Spanish }
        private static readonly Dictionary<string, string[]> translations = new Dictionary<string, string[]>
        {
            { "What city were you born in?", new[] { "Dans quelle ville êtes-vous né(e) ?", "¿En qué ciudad nació?" } },
            { "What was the name of your first pet?", new[] { "Quel était le nom de votre premier animal ?", "¿Cómo se llamaba su primera mascota?" } },
            { "What is your favorite book?", new[] { "Quel est votre livre préféré ?", "¿Cuál es su libro favorito?" } },
            { "What was your childhood nickname?", new[] { "Quel était votre surnom d'enfance ?", "¿Cuál era su apodo de la infancia?" } },
            { "What is your favorite color?", new[] { "Quelle est votre couleur préférée ?", "¿Cuál es su color favorito?" } },
            { "What was the model of your first car?", new[] { "Quel était le modèle de votre première voiture ?", "¿Cuál era el modelo de su primer coche?" } },
            { "What is your favorite food?", new[] { "Quel est votre plat préféré ?", "¿Cuál es su comida favorita?" } },
            { "What is the name of your hometown?", new[] { "Quel est le nom de votre ville natale ?", "¿Cómo se llama su ciudad natal?" } },
            { "What was the name of your elementary school?", new[] { "Quel était le nom de votre école primaire ?", "¿Cómo se llamaba su escuela primaria?" } }
        };

        public static string Translate(string question)
        {
            string language = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

            if (translations.ContainsKey(question))
            {
                if (language == "fr") return translations[question][0];
                if (language == "es") return translations[question][1];
            }

            return question;
        }
    }
}