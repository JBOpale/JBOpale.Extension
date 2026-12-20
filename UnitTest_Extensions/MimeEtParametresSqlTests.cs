using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using JBOpale;

namespace UnitTest_Extensions
{
    [TestClass]
    public class MimeEtParametresSqlTests
    {
        [TestMethod]
        [DataRow(".htm", ".html", "text/html")]
        [DataRow(".jpeg", ".jpg", "image/jpeg")]
        [DataRow(".mid", ".midi", "audio/midi")]
        [DataRow(".tif", ".tiff", "image/tiff")]
        public void GetMime_Variantes_D_Extension(string extension, string variante, string mimeAttendu)
        {
            string description, descriptionVariante;
            Assert.AreEqual(mimeAttendu, Extensions.GetMime(extension, out description));
            Assert.AreEqual(mimeAttendu, Extensions.GetMime(variante, out descriptionVariante));
            Assert.AreNotEqual("", description);
            Assert.AreEqual(description, descriptionVariante);
        }

        [TestMethod]
        public void ToDataTableS_Conserve_Les_Valeurs_Exactes()
        {
            Verifier(0L, long.MaxValue, long.MinValue);
            Verifier(1, -1);
            Verifier(new DateTime(2026, 12, 20, 10, 11, 12, 345).AddTicks(6789), DateTime.MinValue);
            Verifier(new DateTimeOffset(2026, 12, 20, 10, 11, 12, 345, TimeSpan.FromHours(2)));
            Verifier(12.5m, -0.0001m);
            Verifier(0.1, 1.0 / 3.0);
            Verifier(Guid.NewGuid(), Guid.Empty);
            Verifier(TimeSpan.FromMilliseconds(1234));
            Verifier(true, false);
            Verifier(DayOfWeek.Monday, DayOfWeek.Sunday);
        }

        private static void Verifier<T>(params T[] valeurs) where T : struct
        {
            DataTable table = (DataTable)valeurs.ToDataTableS().Value;
            Assert.AreEqual(typeof(T), table.Columns[0].DataType);
            Assert.AreEqual(valeurs.Length, table.Rows.Count);
            for (int i = 0; i < valeurs.Length; i++)
                Assert.AreEqual(valeurs[i], (T)table.Rows[i][0]);
        }
    }
}
