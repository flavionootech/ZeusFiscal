using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Total
{
    public class gTribSNTotal
    {
        [XmlElement(Order = 1)]
        public decimal vIBSSN { get; set; }

        [XmlElement(Order = 2)]
        public decimal vCBSSN { get; set; }
    }
}
