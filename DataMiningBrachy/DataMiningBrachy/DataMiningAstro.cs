using DataBaseStructure;
using DataBaseStructure.AriaBase;
using DataMiningCervix;
using DataWritingTools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DataMining
{
    public class ReplanGroup
    {
        public TreatmentPlanClass OriginalPlan { get; set; }
        public TreatmentPlanClass Replan { get; set; }
    }
    public class ReplanPatient
    {
        public string MRN { get; set; }
        public List<ReplanGroup> TreatmentReplans { get; set; }
        public string ReplanNames { get; set; }
    }
    public class DataMiningAstroClass
    {
        public static List<ReplanPatient> FindReplanPatients(List<PatientClass> patients, int cutoffYear=2023)
        {
            List<ReplanPatient> outPatients = new List<ReplanPatient>();
            foreach (PatientClass patient in patients)
            {
                ReplanPatient outPatient = new ReplanPatient()
                {
                    MRN = patient.MRN,
                    TreatmentReplans = new List<ReplanGroup>()
                };
                bool added = false;
                foreach (CourseClass course in patient.Courses)
                {
                    if (course.TreatmentPlans == null || course.TreatmentPlans.Count < 2)
                    {
                        continue;
                    }
                    List<TreatmentPlanClass> replans = course.TreatmentPlans.Where(tp => (tp.Review.ApprovalStatus == "TreatmentApproved" || 
                    tp.Review.ApprovalStatus == "Retired") && tp.PlanType != "Brachy" && 
                    !tp.PlanName.Contains("ADP") && !tp.PlanName.StartsWith("IM") && tp.Review.ReviewTime.Year >= cutoffYear).ToList();
                    if ( replans.Count < 1)
                    {
                        continue;
                    }
                    foreach(TreatmentPlanClass plan in replans.Where(p => p.Review.ApprovalStatus == "Retired"))
                    {
                        double beamDose = plan.BeamSet?.Beams?.Sum(b => b.BeamMU) ?? 0;
                        PrescriptionTargetClass rxTarget = plan.BeamSet.Prescription?.PrescriptionTargets.FirstOrDefault();
                        if (rxTarget == null || rxTarget.Type != "Volume")
                        {
                            continue;
                        }
                        string rxRoiName = rxTarget.TargetId;
                        List<TreatmentPlanClass> otherPlans = replans.Where(tp => tp != plan && tp.PlanName[0] == plan.PlanName[0]).ToList();
                        otherPlans = otherPlans.Where(p => p.Referenced_Exam_Name == plan.Referenced_Exam_Name).ToList();
                        otherPlans = otherPlans.Where(tp => tp.Review?.ReviewTime != null && plan.Review?.ReviewTime != null &&
                                            Math.Abs((plan.Review.ReviewTime.ToDateTime() - tp.Review.ReviewTime.ToDateTime()).TotalDays) < 8).ToList();
                        if (otherPlans.Count == 1)
                        {
                            TreatmentPlanClass otherPlan  = otherPlans[0];
                            double otherplanMU = otherPlan.BeamSet?.Beams?.Sum(b => b.BeamMU) ?? 0;
                            string otherrxRoiName = otherPlan.BeamSet.Prescription?.PrescriptionTargets.FirstOrDefault().TargetId;
                            if (otherplanMU != beamDose && otherrxRoiName == rxRoiName)
                            {
                                ReplanGroup group = new ReplanGroup()
                                {
                                    OriginalPlan = plan,
                                    Replan = otherPlans[0]
                                };
                                outPatient.TreatmentReplans.Add(group);
                                added = true;
                            }
                        }
                    }
                }
                if (added)
                {
                    outPatient.ReplanNames = string.Join(";", outPatient.TreatmentReplans.Select(p => p.OriginalPlan));
                    outPatients.Add(outPatient);
                }
            }
            return outPatients;
        }

        public static void MainRun()
        {
            string dataDirectory = @"\\ad.ucsd.edu\ahs\CANC\RADONC\BMAnderson\DataBases";
            List<string> jsonFiles = new List<string>();
            jsonFiles = AriaDataBaseJsonReader.ReturnPatientFileNames(@"C:\Users\BRA008\Modular_Projects\LocalDatabases\2026", jsonFiles, "*.json", SearchOption.AllDirectories);
            jsonFiles = AriaDataBaseJsonReader.ReturnPatientFileNames(@"C:\Users\BRA008\Modular_Projects\LocalDatabases\2025", jsonFiles, "*.json", SearchOption.AllDirectories);
            jsonFiles = AriaDataBaseJsonReader.ReturnPatientFileNames(@"C:\Users\BRA008\Modular_Projects\LocalDatabases\2024", jsonFiles, "*.json", SearchOption.AllDirectories);
            //jsonFiles = AriaDataBaseJsonReader.ReturnPatientFileNames(@"C:\Users\BRA008\Modular_Projects\LocalDatabases\2023", jsonFiles, "*.json", SearchOption.AllDirectories);
            //jsonFiles = AriaDataBaseJsonReader.ReturnPatientFileNames(@"C:\Users\BRA008\Modular_Projects\LocalDatabases\2022", jsonFiles, "*.json", SearchOption.AllDirectories);
            //jsonFiles = AriaDataBaseJsonReader.ReturnPatientFileNames(@"C:\Users\BRA008\Modular_Projects\LocalDatabases\2021", jsonFiles, "*.json", SearchOption.AllDirectories);
            //jsonFiles = AriaDataBaseJsonReader.ReturnPatientFileNames(@"C:\Users\BRA008\Modular_Projects\LocalDatabases\2020", jsonFiles, "*.json", SearchOption.AllDirectories);
            List<PatientClass> allPatients = new List<PatientClass>();
            allPatients = AriaDataBaseJsonReader.ReadPatientFiles(jsonFiles);
            var replanPatients = FindReplanPatients(allPatients, 2024);
            string outputCsvPath = Path.Combine(dataDirectory, "ReplanPatients.csv");
            CsvTools.WriteToCsv(replanPatients, outputCsvPath);
            JsonSerializer.SaveToJsonFile(replanPatients, Path.Combine(dataDirectory, "ReplanPatients.json"));
        }
    }


}
