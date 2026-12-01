using System.ComponentModel;
using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Identificacao
{
    public enum tpOperGov
    {
        [Description("Fornecimento com pagamento posterior")]
        [XmlEnum("1")]
        Fornecimento = 1,

        [Description("Recebimento do pagamento com fornecimento já realizado")]
        [XmlEnum("2")]
        RecebimentoPagamento = 2,

        [Description("Fornecimento com pagamento já realizado")]
        [XmlEnum("3")]
        FornecimentoPagamentoRealizado = 3,

        [Description("Recebimento do pagamento com fornecimento posterior")]
        [XmlEnum("4")]
        RecebimentoPagamentoFornecimentoPosterior = 4,
    }
}
