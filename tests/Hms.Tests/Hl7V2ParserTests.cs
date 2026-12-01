using Hms.Infrastructure.Integration; using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Hms.Tests;
[TestClass] public class Hl7V2ParserTests
{
 [TestMethod] public void ParseObservation_ReadsPatientAndObxFields()
 { var msg="MSH|^~\\&|DEV|LAB|HMS|HOSP|202601011200||ORU^R01|1|P|2.5\rPID|1||MRN123||DOE^JANE\rOBR|1|PLACER1|FILLER1|CBC\rOBX|1|NM|WBC^White Blood Cells||7.2|10^9/L|4-11|N|||F"; var result=new Hl7V2Parser().ParseObservation(msg);
  Assert.AreEqual("MRN123",result.PatientId); Assert.AreEqual("WBC^White Blood Cells",result.ObservationCode); Assert.AreEqual("7.2",result.Value); Assert.AreEqual("10^9/L",result.Units); }
 [TestMethod] public void ParseObservation_ThrowsWhenObxMissing() { Assert.ThrowsException<FormatException>(()=>new Hl7V2Parser().ParseObservation("MSH|^~\\&|A|B|C|D|20260101||ADT^A01|1|P|2.5")); }
}