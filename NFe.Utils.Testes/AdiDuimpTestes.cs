using System.IO;
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Detalhe.DeclaracaoImportacao;
using Xunit;

namespace NFe.Utils.Testes
{
    public class AdiDuimpTestes
    {
        [Fact]
        public void DuimpNaoSerializaNumeroDaAdicaoAusente()
        {
            var xml = Serializar(new adi { nSeqAdic = 1, cFabricante = "FAB" });
            Assert.DoesNotContain("<nAdicao>", xml);
        }

        [Fact]
        public void DiPreservaNumeroDaAdicaoInformado()
        {
            var xml = Serializar(new adi { nAdicao = 2, nSeqAdic = 1, cFabricante = "FAB" });
            Assert.Contains("<nAdicao>2</nAdicao>", xml);
        }

        private static string Serializar(adi adicao)
        {
            var serializer = new XmlSerializer(typeof(adi));
            using var writer = new StringWriter();
            serializer.Serialize(writer, adicao);
            return writer.ToString();
        }
    }
}
