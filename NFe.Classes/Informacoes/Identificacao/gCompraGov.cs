using NFe.Classes.Informacoes.Identificacao.Tipos;

using System.Collections.Generic;
using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Identificacao
{
    public class gCompraGov
    {
        private decimal _pRedutor;

        // B32
        public TipoEnteGov tpEnteGov { get; set; }

        // B33
        public decimal pRedutor
        {
            get => _pRedutor.Arredondar(4);
            set => _pRedutor = value.Arredondar(4);
        }

        // B34
        public tpOperGov tpOperGov { get; set; }

        // BB05
        [XmlElement("refDFeAnt")]
        public List<string> refDFeAnt { get; set; }
    }
}
