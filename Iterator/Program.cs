using Iterator;

MultiplesGenerator MG = new MultiplesGenerator();

var newMG = MG.GetMultiplesOf(2,20);
var newMGFive = MG.GetMultiplesOfSkipFive(2, 20);


foreach (var m in newMG)
{
    Console.Write(m + "; ");

}
Console.WriteLine();
foreach (var m in newMGFive)
{
    Console.Write(m + "; ");
}