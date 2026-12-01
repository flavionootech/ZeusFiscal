using CTe.Classes.Informacoes.Tipos;
using DFe.Classes;
using System.Xml.Serialization;

namespace CTe.Classes.Informacoes.Identificacao
{
    public class gCompraGov
    {
        private decimal _pRedutor;

        public TipoEnteGov tpEnteGov { get; set; }

        public decimal pRedutor
        {
            get => _pRedutor.Arredondar(4);
            set => _pRedutor = value.Arredondar(4);
        }

        public int tpOperGov { get; set; }

        [XmlElement("refDFeAnt")]
        public string[] refDFeAnt { get; set; }

    }
}
