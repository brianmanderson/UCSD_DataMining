using DataBaseFileManager;
using DataMiningCervix;
using DataWritingTools;
using FindingHAPatients;
using FindingHighModulationPatients;
using SendEmailCSharp;
using TreatmentTimeStamps;
namespace DataMining
{
    class Program
    {
        static void QueryAria()
        {
            
        }
        public static void CreateAriaCSVForDataMining()
        {
            // Code to create the CSV file that will determine what patients have been updated and need to be rerun
            MainRun.Update();
        }
        static void Main(string[] args)
        {
            //DataMiningCervixClass.MainRun();
            //DataMiningAstroClass.MainRun();
            CreateAriaCSVForDataMining();
            FileSync.SyncFilesParallel(@"\\ad.ucsd.edu\ahs\CANC\RADONC\BMAnderson\DataBases", @"C:\Users\BRA008\Modular_Projects\LocalDatabases", maxDegreeOfParallelism: -1);
            //UpdatingTools.RunUpdate();
            //UpdatingTools.UpdatePatients();
            //return;
            //TreatmentTimeStamps.Main.MainRun();

            //return;
            //
            //DataMiningImaging.MainImaging();
            //DataMiningCervixClass.MainRun();
            //string[] k = { "BrianAnderson@health.ucsd.edu" };
            //SendEmailClass.SendEmail("rmanger@health.ucsd.edu", k, "Great email!", "I love it, great job");
            //DataMiningImaging.MainImaging();
            //QueryAria();

            return;
            
            //return;
            //FindModulationPatientsClass findModulationPatients = new FindModulationPatientsClass();
            //findModulationPatients.Main(args);
            FindHAPatientsClass.MainRun();
            //DataMiningReTreat.MainRun();
            return;
            DataMiningCylinder dataMiningCylinder = new DataMiningCylinder();
            dataMiningCylinder.Main(args);
            DataMiningSkin dataMiningSkin = new DataMiningSkin();
            dataMiningSkin.Main(args);
        }
    }
}