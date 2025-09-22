using System.ComponentModel;

namespace UWContractManager.Components.Helpers;

public class Enums
{
    public enum HealthEquityType
    {
        NO,
        EE,
        ER,
        NULL
    }
    public enum ReportType
    {
        PDF,
        XLS
    }
    public enum ReportVariation
    {
        Fee_Distribution,
        Billed_Rates,
        Cobra_Rates,
        Billed_and_Cobra_Rates
    }
    
    public enum SubmissionStatus : byte
    {
        None = 0,
        Saved = 10,
        Submitted = 20,
  
        // Blue Rule Checking Post Submission Strategy
        [Description("Rules Violated")]
        BlueRulesViolated = 30,
        [Description("Rules Check Failed")]
        BlueRuleCheckingFailed = 39,
  
        // Document Generation Post Submission Strategy
        [Description("Doc Review Needed")]
        DocumentReviewNeeded = 40,
        [Description("Gen Rates PDF Failed")]
        GeneratingRatesPdfFailed = 44,
        [Description("Gen Contact Sheet Failed")]
        GeneratingContactSheetFailed = 45,
        [Description("Gen EE Packet Failed")]
        GeneratingEePacketFailed = 46,
        [Description("Gen Benefit Summary Failed")]
        GeneratingBenefitSummaryFailed = 47,
        [Description("Stitching EE Packet Failed")]
        StitchingEePacketFailed = 48,
        [Description("Doc Gen Failed")]
        DocumentGenerationFailed = 49,
  
        // Finalizing Post Submission Strategy
        [Description("Checklist Prep")]
        ChecklistPreparation = 50,
        [Description("Copying EE Packet Failed")]
        CopyingEePacketFailed = 57,
        [Description("Kaiser Assign Failed")]
        AssigningKaiserNumberFailed = 58,
        [Description("Finalizing Failed")]
        FinalizingFailed = 59,
  
        Completed = 100,
        All = 101
    }
}

