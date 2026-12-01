using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    public class gIBSSN
    {
        [XmlElement(Order = 1)]
        public decimal pIBSSN { get; set; }

        [XmlElement(Order = 2)]
        public decimal vIBSSN { get; set; }
    }
}
