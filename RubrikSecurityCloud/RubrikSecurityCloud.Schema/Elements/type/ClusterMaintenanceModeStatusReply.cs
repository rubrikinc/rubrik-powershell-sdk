// ClusterMaintenanceModeStatusReply.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Reflection;
using System.Text.RegularExpressions;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region ClusterMaintenanceModeStatusReply
    public class ClusterMaintenanceModeStatusReply: BaseType
    {
        #region members

        //      C# -> MaintenanceModeNodeStage? InProgressNodeStage
        // GraphQL -> inProgressNodeStage: MaintenanceModeNodeStage! (enum)
        [JsonProperty("inProgressNodeStage")]
        public MaintenanceModeNodeStage? InProgressNodeStage { get; set; }

        //      C# -> MaintenanceModeType? Mode
        // GraphQL -> mode: MaintenanceModeType! (enum)
        [JsonProperty("mode")]
        public MaintenanceModeType? Mode { get; set; }

        //      C# -> MaintenanceModeSessionStatus? Status
        // GraphQL -> status: MaintenanceModeSessionStatus! (enum)
        [JsonProperty("status")]
        public MaintenanceModeSessionStatus? Status { get; set; }

        //      C# -> List<System.String>? CompletedNodeIds
        // GraphQL -> completedNodeIds: [String!]! (scalar)
        [JsonProperty("completedNodeIds")]
        public List<System.String>? CompletedNodeIds { get; set; }

        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        [JsonProperty("createdAt")]
        public DateTime? CreatedAt { get; set; }

        //      C# -> DateTime? EndedAt
        // GraphQL -> endedAt: DateTime (scalar)
        [JsonProperty("endedAt")]
        public DateTime? EndedAt { get; set; }

        //      C# -> DateTime? EnteredAt
        // GraphQL -> enteredAt: DateTime (scalar)
        [JsonProperty("enteredAt")]
        public DateTime? EnteredAt { get; set; }

        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String! (scalar)
        [JsonProperty("errorMessage")]
        public System.String? ErrorMessage { get; set; }

        //      C# -> DateTime? ExitTime
        // GraphQL -> exitTime: DateTime (scalar)
        [JsonProperty("exitTime")]
        public DateTime? ExitTime { get; set; }

        //      C# -> System.String? InProgressNodeId
        // GraphQL -> inProgressNodeId: String! (scalar)
        [JsonProperty("inProgressNodeId")]
        public System.String? InProgressNodeId { get; set; }

        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        [JsonProperty("message")]
        public System.String? Message { get; set; }

        //      C# -> List<System.String>? PendingNodeIds
        // GraphQL -> pendingNodeIds: [String!]! (scalar)
        [JsonProperty("pendingNodeIds")]
        public List<System.String>? PendingNodeIds { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ClusterMaintenanceModeStatusReply";
    }

    public ClusterMaintenanceModeStatusReply Set(
        MaintenanceModeNodeStage? InProgressNodeStage = null,
        MaintenanceModeType? Mode = null,
        MaintenanceModeSessionStatus? Status = null,
        List<System.String>? CompletedNodeIds = null,
        DateTime? CreatedAt = null,
        DateTime? EndedAt = null,
        DateTime? EnteredAt = null,
        System.String? ErrorMessage = null,
        DateTime? ExitTime = null,
        System.String? InProgressNodeId = null,
        System.String? Message = null,
        List<System.String>? PendingNodeIds = null
    ) 
    {
        if ( InProgressNodeStage != null ) {
            this.InProgressNodeStage = InProgressNodeStage;
        }
        if ( Mode != null ) {
            this.Mode = Mode;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( CompletedNodeIds != null ) {
            this.CompletedNodeIds = CompletedNodeIds;
        }
        if ( CreatedAt != null ) {
            this.CreatedAt = CreatedAt;
        }
        if ( EndedAt != null ) {
            this.EndedAt = EndedAt;
        }
        if ( EnteredAt != null ) {
            this.EnteredAt = EnteredAt;
        }
        if ( ErrorMessage != null ) {
            this.ErrorMessage = ErrorMessage;
        }
        if ( ExitTime != null ) {
            this.ExitTime = ExitTime;
        }
        if ( InProgressNodeId != null ) {
            this.InProgressNodeId = InProgressNodeId;
        }
        if ( Message != null ) {
            this.Message = Message;
        }
        if ( PendingNodeIds != null ) {
            this.PendingNodeIds = PendingNodeIds;
        }
        return this;
    }

        //[JsonIgnore]
    // AsFieldSpec returns a string that denotes what
    // fields are not null, recursively for non-scalar fields.
    public override string AsFieldSpec(FieldSpecConfig? conf=null)
    {
        conf=(conf==null)?new FieldSpecConfig():conf;
        if (this.IsComposite() && ! conf.IgnoreComposition) {
            return InterfaceHelper.CompositeAsFieldSpec((BaseType)this, conf);
        }
        string ind = conf.IndentStr();
        string s = "";
        //      C# -> MaintenanceModeNodeStage? InProgressNodeStage
        // GraphQL -> inProgressNodeStage: MaintenanceModeNodeStage! (enum)
        if (this.InProgressNodeStage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "inProgressNodeStage\n" ;
            } else {
                s += ind + "inProgressNodeStage\n" ;
            }
        }
        //      C# -> MaintenanceModeType? Mode
        // GraphQL -> mode: MaintenanceModeType! (enum)
        if (this.Mode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "mode\n" ;
            } else {
                s += ind + "mode\n" ;
            }
        }
        //      C# -> MaintenanceModeSessionStatus? Status
        // GraphQL -> status: MaintenanceModeSessionStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> List<System.String>? CompletedNodeIds
        // GraphQL -> completedNodeIds: [String!]! (scalar)
        if (this.CompletedNodeIds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "completedNodeIds\n" ;
            } else {
                s += ind + "completedNodeIds\n" ;
            }
        }
        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        if (this.CreatedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "createdAt\n" ;
            } else {
                s += ind + "createdAt\n" ;
            }
        }
        //      C# -> DateTime? EndedAt
        // GraphQL -> endedAt: DateTime (scalar)
        if (this.EndedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "endedAt\n" ;
            } else {
                s += ind + "endedAt\n" ;
            }
        }
        //      C# -> DateTime? EnteredAt
        // GraphQL -> enteredAt: DateTime (scalar)
        if (this.EnteredAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "enteredAt\n" ;
            } else {
                s += ind + "enteredAt\n" ;
            }
        }
        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String! (scalar)
        if (this.ErrorMessage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "errorMessage\n" ;
            } else {
                s += ind + "errorMessage\n" ;
            }
        }
        //      C# -> DateTime? ExitTime
        // GraphQL -> exitTime: DateTime (scalar)
        if (this.ExitTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "exitTime\n" ;
            } else {
                s += ind + "exitTime\n" ;
            }
        }
        //      C# -> System.String? InProgressNodeId
        // GraphQL -> inProgressNodeId: String! (scalar)
        if (this.InProgressNodeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "inProgressNodeId\n" ;
            } else {
                s += ind + "inProgressNodeId\n" ;
            }
        }
        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        if (this.Message != null) {
            if (conf.Flat) {
                s += conf.Prefix + "message\n" ;
            } else {
                s += ind + "message\n" ;
            }
        }
        //      C# -> List<System.String>? PendingNodeIds
        // GraphQL -> pendingNodeIds: [String!]! (scalar)
        if (this.PendingNodeIds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "pendingNodeIds\n" ;
            } else {
                s += ind + "pendingNodeIds\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> MaintenanceModeNodeStage? InProgressNodeStage
        // GraphQL -> inProgressNodeStage: MaintenanceModeNodeStage! (enum)
        if (ec.Includes("inProgressNodeStage",true))
        {
            if(this.InProgressNodeStage == null) {

                this.InProgressNodeStage = new MaintenanceModeNodeStage();

            } else {


            }
        }
        else if (this.InProgressNodeStage != null && ec.Excludes("inProgressNodeStage",true))
        {
            this.InProgressNodeStage = null;
        }
        //      C# -> MaintenanceModeType? Mode
        // GraphQL -> mode: MaintenanceModeType! (enum)
        if (ec.Includes("mode",true))
        {
            if(this.Mode == null) {

                this.Mode = new MaintenanceModeType();

            } else {


            }
        }
        else if (this.Mode != null && ec.Excludes("mode",true))
        {
            this.Mode = null;
        }
        //      C# -> MaintenanceModeSessionStatus? Status
        // GraphQL -> status: MaintenanceModeSessionStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new MaintenanceModeSessionStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> List<System.String>? CompletedNodeIds
        // GraphQL -> completedNodeIds: [String!]! (scalar)
        if (ec.Includes("completedNodeIds",true))
        {
            if(this.CompletedNodeIds == null) {

                this.CompletedNodeIds = new List<System.String>();

            } else {


            }
        }
        else if (this.CompletedNodeIds != null && ec.Excludes("completedNodeIds",true))
        {
            this.CompletedNodeIds = null;
        }
        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        if (ec.Includes("createdAt",true))
        {
            if(this.CreatedAt == null) {

                this.CreatedAt = new DateTime();

            } else {


            }
        }
        else if (this.CreatedAt != null && ec.Excludes("createdAt",true))
        {
            this.CreatedAt = null;
        }
        //      C# -> DateTime? EndedAt
        // GraphQL -> endedAt: DateTime (scalar)
        if (ec.Includes("endedAt",true))
        {
            if(this.EndedAt == null) {

                this.EndedAt = new DateTime();

            } else {


            }
        }
        else if (this.EndedAt != null && ec.Excludes("endedAt",true))
        {
            this.EndedAt = null;
        }
        //      C# -> DateTime? EnteredAt
        // GraphQL -> enteredAt: DateTime (scalar)
        if (ec.Includes("enteredAt",true))
        {
            if(this.EnteredAt == null) {

                this.EnteredAt = new DateTime();

            } else {


            }
        }
        else if (this.EnteredAt != null && ec.Excludes("enteredAt",true))
        {
            this.EnteredAt = null;
        }
        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String! (scalar)
        if (ec.Includes("errorMessage",true))
        {
            if(this.ErrorMessage == null) {

                this.ErrorMessage = "FETCH";

            } else {


            }
        }
        else if (this.ErrorMessage != null && ec.Excludes("errorMessage",true))
        {
            this.ErrorMessage = null;
        }
        //      C# -> DateTime? ExitTime
        // GraphQL -> exitTime: DateTime (scalar)
        if (ec.Includes("exitTime",true))
        {
            if(this.ExitTime == null) {

                this.ExitTime = new DateTime();

            } else {


            }
        }
        else if (this.ExitTime != null && ec.Excludes("exitTime",true))
        {
            this.ExitTime = null;
        }
        //      C# -> System.String? InProgressNodeId
        // GraphQL -> inProgressNodeId: String! (scalar)
        if (ec.Includes("inProgressNodeId",true))
        {
            if(this.InProgressNodeId == null) {

                this.InProgressNodeId = "FETCH";

            } else {


            }
        }
        else if (this.InProgressNodeId != null && ec.Excludes("inProgressNodeId",true))
        {
            this.InProgressNodeId = null;
        }
        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        if (ec.Includes("message",true))
        {
            if(this.Message == null) {

                this.Message = "FETCH";

            } else {


            }
        }
        else if (this.Message != null && ec.Excludes("message",true))
        {
            this.Message = null;
        }
        //      C# -> List<System.String>? PendingNodeIds
        // GraphQL -> pendingNodeIds: [String!]! (scalar)
        if (ec.Includes("pendingNodeIds",true))
        {
            if(this.PendingNodeIds == null) {

                this.PendingNodeIds = new List<System.String>();

            } else {


            }
        }
        else if (this.PendingNodeIds != null && ec.Excludes("pendingNodeIds",true))
        {
            this.PendingNodeIds = null;
        }
    }


    #endregion

    } // class ClusterMaintenanceModeStatusReply
    
    #endregion

    public static class ListClusterMaintenanceModeStatusReplyExtensions
    {
        // This SDK uses the convention of defining field specs as
        // the collection of properties that are not null in an object.
        // When creating a field spec for an object, we look at whether
        // the object is a list or not, and whether it implements an interface
        // or not. The following are the possible combinations:
        // S or L: single object or list object
        // SD or II: self-defined or interface-implementing
        // | S/L | SD/II | How fied spec is created
        // |-----|-------|-------------------------
        // | S   | SD    | all properties (including nested objects) that are not null are included in the field spec.
        // | L   | SD    | the field spec of the first item in the list is used. Other items are ignored.
        // | S   | II    | same as S-SD if object is not composite. If object is composite, the field spec of each item in the composition is included as an inline fragment (... on)
        // | L   | II    | the field spec of each item in the list is included as an inline fragment (... on)
        //
        // Note that L-II means that each item in the list is II (not the list itself).
        // This function handles L-SD and L-II cases.
        public static string AsFieldSpec(
            this List<ClusterMaintenanceModeStatusReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ClusterMaintenanceModeStatusReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ClusterMaintenanceModeStatusReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ClusterMaintenanceModeStatusReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ClusterMaintenanceModeStatusReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types