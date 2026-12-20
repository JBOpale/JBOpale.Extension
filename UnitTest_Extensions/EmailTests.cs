using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using JBOpale;

namespace UnitTest_Extensions
{
    [TestClass]
    public class EmailTests
    {
        [TestMethod]
        public void IsValidEmail_Formes_Courantes()
        {
            Assert.IsTrue("prenom.nom+test@sous.domaine.fr".IsValidEmail());
            Assert.IsTrue("  a@b.fr \n".IsValidEmail());
            Assert.IsFalse(((string)null).IsValidEmail());
            Assert.IsFalse("   ".IsValidEmail());
            Assert.IsFalse("a b@c.fr".IsValidEmail());
            Assert.IsFalse("a@b@c.fr".IsValidEmail());
            Assert.IsFalse("@b.fr".IsValidEmail());
            Assert.IsFalse("a@".IsValidEmail());
        }

        [TestMethod]
        public void IsValidEmail_Longueur_Limitee_A_254()
        {
            Assert.IsTrue((new string('a', 249) + "@b.fr").IsValidEmail());
            Assert.IsFalse((new string('a', 250) + "@b.fr").IsValidEmail());
        }

        /// <summary>
        /// Saisie qui bloquait un cœur pendant plusieurs secondes avec l'ancienne expression régulière.
        /// </summary>
        [TestMethod]
        [Timeout(5000)]
        public void IsValidEmail_Saisie_Hostile_Refusee_Rapidement()
        {
            Assert.IsFalse(("a@" + new string('.', 200000) + "@").IsValidEmail());
        }

        /// <summary>
        /// Toutes les chaînes de 0 à 7 caractères sur un alphabet réduit donnent le même résultat qu'avec l'ancienne expression régulière.
        /// </summary>
        [TestMethod]
        public void IsValidEmail_Identique_A_L_Ancienne_Expression()
        {
            Regex ancienne = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant);
            List<string> niveau = new List<string> { "" };
            for (int longueur = 0; longueur <= 7; longueur++)
            {
                List<string> suivant = new List<string>();
                foreach (string s in niveau)
                {
                    Assert.AreEqual(ancienne.IsMatch(s.Trim()), s.IsValidEmail(), "Chaîne : [" + s + "]");
                    foreach (char c in "a@. ") suivant.Add(s + c);
                }
                niveau = suivant;
            }
        }
    }
}
