namespace CTe.Classes.Informacoes.Impostos.Tributacao
{
    public class gTribSN
    {
        public gIBSSN gIBSSN { get; set; }
        public gCBSSN gCBSSN { get; set; }
    }

    public class gIBSSN
    {
        public decimal pIBSSN { get; set; }
        public decimal vIBSSN { get; set; }
    }

    public class gCBSSN
    {
        public decimal pCBSSN { get; set; }
        public decimal vCBSSN { get; set; }
    }
}
