using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace UWContracts.Server.Models;

public class ChangeLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ID { get; set; }  // ObjectId in MongoDB

    public DateTime ChangeDate { get; set; }
    public string ChangeForm { get; set; }
    public string ChangeField { get; set; }
    public string ChangeUser { get; set; }
    public string BeforeValue { get; set; }
    public string AfterValue { get; set; }
    public string EmployerNumber { get; set; }
    public string RelatedGuid { get; set; }
}