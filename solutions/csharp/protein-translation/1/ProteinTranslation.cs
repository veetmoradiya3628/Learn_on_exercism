public static class ProteinTranslation
{
   public static string[] Proteins(string strand)
    {
    List<string> list = new();

    for (var i = 0; i + 3 <= strand.Length; i += 3)
    {
        string code = strand.Substring(i, 3);
        switch (code)
        {
            case "AUG":
                list.Add("Methionine"); break;
            case "UUU":
            case "UUC":
                list.Add("Phenylalanine"); break;
            case "UUA":
            case "UUG":
                list.Add("Leucine"); break;
            case "UCU":
            case "UCC":
            case "UCA":
            case "UCG":
                list.Add("Serine"); break;
            case "UAU":
            case "UAC":
                list.Add("Tyrosine"); break;
            case "UGU":
            case "UGC":
                list.Add("Cysteine"); break;
            case "UGG":
                list.Add("Tryptophan"); break;
            case "UAA":
            case "UAG":
            case "UGA":
                return list.ToArray();
            default:
                throw new ArgumentException("Invalid codon");
        }
    }
    return list.ToArray();
}   
}