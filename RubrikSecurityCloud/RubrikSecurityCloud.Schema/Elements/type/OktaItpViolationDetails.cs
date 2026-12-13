// OktaItpViolationDetails.cs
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
    #region OktaItpViolationDetails
 
    public class OktaItpViolationDetails: BaseType, ViolationDetailsUnion
    {
        #region members

        //      C# -> IdpType? UserIdpType
        // GraphQL -> userIdpType: IdpType! (enum)
        [JsonProperty("userIdpType")]
        public IdpType? UserIdpType { get; set; }

        //      C# -> System.String? ActorId
        // GraphQL -> actorId: String! (scalar)
        [JsonProperty("actorId")]
        public System.String? ActorId { get; set; }

        //      C# -> System.String? ClientCountry
        // GraphQL -> clientCountry: String! (scalar)
        [JsonProperty("clientCountry")]
        public System.String? ClientCountry { get; set; }

        //      C# -> System.String? ClientIp
        // GraphQL -> clientIp: String! (scalar)
        [JsonProperty("clientIp")]
        public System.String? ClientIp { get; set; }

        //      C# -> System.String? DetectionDescription
        // GraphQL -> detectionDescription: String! (scalar)
        [JsonProperty("detectionDescription")]
        public System.String? DetectionDescription { get; set; }

        //      C# -> System.String? DetectionName
        // GraphQL -> detectionName: String! (scalar)
        [JsonProperty("detectionName")]
        public System.String? DetectionName { get; set; }

        //      C# -> DateTime? DetectionTime
        // GraphQL -> detectionTime: DateTime (scalar)
        [JsonProperty("detectionTime")]
        public DateTime? DetectionTime { get; set; }

        //      C# -> System.String? EventType
        // GraphQL -> eventType: String! (scalar)
        [JsonProperty("eventType")]
        public System.String? EventType { get; set; }

        //      C# -> System.String? EventUuid
        // GraphQL -> eventUuid: String! (scalar)
        [JsonProperty("eventUuid")]
        public System.String? EventUuid { get; set; }

        //      C# -> System.String? MitreTactic
        // GraphQL -> mitreTactic: String! (scalar)
        [JsonProperty("mitreTactic")]
        public System.String? MitreTactic { get; set; }

        //      C# -> System.String? OktaUserId
        // GraphQL -> oktaUserId: String! (scalar)
        [JsonProperty("oktaUserId")]
        public System.String? OktaUserId { get; set; }

        //      C# -> System.String? PolicyDisplayName
        // GraphQL -> policyDisplayName: String! (scalar)
        [JsonProperty("policyDisplayName")]
        public System.String? PolicyDisplayName { get; set; }

        //      C# -> System.String? RiskLevel
        // GraphQL -> riskLevel: String! (scalar)
        [JsonProperty("riskLevel")]
        public System.String? RiskLevel { get; set; }

        //      C# -> System.String? RiskReasons
        // GraphQL -> riskReasons: String! (scalar)
        [JsonProperty("riskReasons")]
        public System.String? RiskReasons { get; set; }

        //      C# -> System.String? SystemLogUrl
        // GraphQL -> systemLogUrl: String! (scalar)
        [JsonProperty("systemLogUrl")]
        public System.String? SystemLogUrl { get; set; }

        //      C# -> System.String? UserAlternateId
        // GraphQL -> userAlternateId: String! (scalar)
        [JsonProperty("userAlternateId")]
        public System.String? UserAlternateId { get; set; }

        //      C# -> System.String? UserDisplayName
        // GraphQL -> userDisplayName: String! (scalar)
        [JsonProperty("userDisplayName")]
        public System.String? UserDisplayName { get; set; }

        //      C# -> System.String? UserDomainFid
        // GraphQL -> userDomainFid: String! (scalar)
        [JsonProperty("userDomainFid")]
        public System.String? UserDomainFid { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaItpViolationDetails";
    }

    public OktaItpViolationDetails Set(
        IdpType? UserIdpType = null,
        System.String? ActorId = null,
        System.String? ClientCountry = null,
        System.String? ClientIp = null,
        System.String? DetectionDescription = null,
        System.String? DetectionName = null,
        DateTime? DetectionTime = null,
        System.String? EventType = null,
        System.String? EventUuid = null,
        System.String? MitreTactic = null,
        System.String? OktaUserId = null,
        System.String? PolicyDisplayName = null,
        System.String? RiskLevel = null,
        System.String? RiskReasons = null,
        System.String? SystemLogUrl = null,
        System.String? UserAlternateId = null,
        System.String? UserDisplayName = null,
        System.String? UserDomainFid = null
    ) 
    {
        if ( UserIdpType != null ) {
            this.UserIdpType = UserIdpType;
        }
        if ( ActorId != null ) {
            this.ActorId = ActorId;
        }
        if ( ClientCountry != null ) {
            this.ClientCountry = ClientCountry;
        }
        if ( ClientIp != null ) {
            this.ClientIp = ClientIp;
        }
        if ( DetectionDescription != null ) {
            this.DetectionDescription = DetectionDescription;
        }
        if ( DetectionName != null ) {
            this.DetectionName = DetectionName;
        }
        if ( DetectionTime != null ) {
            this.DetectionTime = DetectionTime;
        }
        if ( EventType != null ) {
            this.EventType = EventType;
        }
        if ( EventUuid != null ) {
            this.EventUuid = EventUuid;
        }
        if ( MitreTactic != null ) {
            this.MitreTactic = MitreTactic;
        }
        if ( OktaUserId != null ) {
            this.OktaUserId = OktaUserId;
        }
        if ( PolicyDisplayName != null ) {
            this.PolicyDisplayName = PolicyDisplayName;
        }
        if ( RiskLevel != null ) {
            this.RiskLevel = RiskLevel;
        }
        if ( RiskReasons != null ) {
            this.RiskReasons = RiskReasons;
        }
        if ( SystemLogUrl != null ) {
            this.SystemLogUrl = SystemLogUrl;
        }
        if ( UserAlternateId != null ) {
            this.UserAlternateId = UserAlternateId;
        }
        if ( UserDisplayName != null ) {
            this.UserDisplayName = UserDisplayName;
        }
        if ( UserDomainFid != null ) {
            this.UserDomainFid = UserDomainFid;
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
        //      C# -> IdpType? UserIdpType
        // GraphQL -> userIdpType: IdpType! (enum)
        if (this.UserIdpType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "userIdpType\n" ;
            } else {
                s += ind + "userIdpType\n" ;
            }
        }
        //      C# -> System.String? ActorId
        // GraphQL -> actorId: String! (scalar)
        if (this.ActorId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "actorId\n" ;
            } else {
                s += ind + "actorId\n" ;
            }
        }
        //      C# -> System.String? ClientCountry
        // GraphQL -> clientCountry: String! (scalar)
        if (this.ClientCountry != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clientCountry\n" ;
            } else {
                s += ind + "clientCountry\n" ;
            }
        }
        //      C# -> System.String? ClientIp
        // GraphQL -> clientIp: String! (scalar)
        if (this.ClientIp != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clientIp\n" ;
            } else {
                s += ind + "clientIp\n" ;
            }
        }
        //      C# -> System.String? DetectionDescription
        // GraphQL -> detectionDescription: String! (scalar)
        if (this.DetectionDescription != null) {
            if (conf.Flat) {
                s += conf.Prefix + "detectionDescription\n" ;
            } else {
                s += ind + "detectionDescription\n" ;
            }
        }
        //      C# -> System.String? DetectionName
        // GraphQL -> detectionName: String! (scalar)
        if (this.DetectionName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "detectionName\n" ;
            } else {
                s += ind + "detectionName\n" ;
            }
        }
        //      C# -> DateTime? DetectionTime
        // GraphQL -> detectionTime: DateTime (scalar)
        if (this.DetectionTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "detectionTime\n" ;
            } else {
                s += ind + "detectionTime\n" ;
            }
        }
        //      C# -> System.String? EventType
        // GraphQL -> eventType: String! (scalar)
        if (this.EventType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "eventType\n" ;
            } else {
                s += ind + "eventType\n" ;
            }
        }
        //      C# -> System.String? EventUuid
        // GraphQL -> eventUuid: String! (scalar)
        if (this.EventUuid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "eventUuid\n" ;
            } else {
                s += ind + "eventUuid\n" ;
            }
        }
        //      C# -> System.String? MitreTactic
        // GraphQL -> mitreTactic: String! (scalar)
        if (this.MitreTactic != null) {
            if (conf.Flat) {
                s += conf.Prefix + "mitreTactic\n" ;
            } else {
                s += ind + "mitreTactic\n" ;
            }
        }
        //      C# -> System.String? OktaUserId
        // GraphQL -> oktaUserId: String! (scalar)
        if (this.OktaUserId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "oktaUserId\n" ;
            } else {
                s += ind + "oktaUserId\n" ;
            }
        }
        //      C# -> System.String? PolicyDisplayName
        // GraphQL -> policyDisplayName: String! (scalar)
        if (this.PolicyDisplayName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyDisplayName\n" ;
            } else {
                s += ind + "policyDisplayName\n" ;
            }
        }
        //      C# -> System.String? RiskLevel
        // GraphQL -> riskLevel: String! (scalar)
        if (this.RiskLevel != null) {
            if (conf.Flat) {
                s += conf.Prefix + "riskLevel\n" ;
            } else {
                s += ind + "riskLevel\n" ;
            }
        }
        //      C# -> System.String? RiskReasons
        // GraphQL -> riskReasons: String! (scalar)
        if (this.RiskReasons != null) {
            if (conf.Flat) {
                s += conf.Prefix + "riskReasons\n" ;
            } else {
                s += ind + "riskReasons\n" ;
            }
        }
        //      C# -> System.String? SystemLogUrl
        // GraphQL -> systemLogUrl: String! (scalar)
        if (this.SystemLogUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "systemLogUrl\n" ;
            } else {
                s += ind + "systemLogUrl\n" ;
            }
        }
        //      C# -> System.String? UserAlternateId
        // GraphQL -> userAlternateId: String! (scalar)
        if (this.UserAlternateId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "userAlternateId\n" ;
            } else {
                s += ind + "userAlternateId\n" ;
            }
        }
        //      C# -> System.String? UserDisplayName
        // GraphQL -> userDisplayName: String! (scalar)
        if (this.UserDisplayName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "userDisplayName\n" ;
            } else {
                s += ind + "userDisplayName\n" ;
            }
        }
        //      C# -> System.String? UserDomainFid
        // GraphQL -> userDomainFid: String! (scalar)
        if (this.UserDomainFid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "userDomainFid\n" ;
            } else {
                s += ind + "userDomainFid\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> IdpType? UserIdpType
        // GraphQL -> userIdpType: IdpType! (enum)
        if (ec.Includes("userIdpType",true))
        {
            if(this.UserIdpType == null) {

                this.UserIdpType = new IdpType();

            } else {


            }
        }
        else if (this.UserIdpType != null && ec.Excludes("userIdpType",true))
        {
            this.UserIdpType = null;
        }
        //      C# -> System.String? ActorId
        // GraphQL -> actorId: String! (scalar)
        if (ec.Includes("actorId",true))
        {
            if(this.ActorId == null) {

                this.ActorId = "FETCH";

            } else {


            }
        }
        else if (this.ActorId != null && ec.Excludes("actorId",true))
        {
            this.ActorId = null;
        }
        //      C# -> System.String? ClientCountry
        // GraphQL -> clientCountry: String! (scalar)
        if (ec.Includes("clientCountry",true))
        {
            if(this.ClientCountry == null) {

                this.ClientCountry = "FETCH";

            } else {


            }
        }
        else if (this.ClientCountry != null && ec.Excludes("clientCountry",true))
        {
            this.ClientCountry = null;
        }
        //      C# -> System.String? ClientIp
        // GraphQL -> clientIp: String! (scalar)
        if (ec.Includes("clientIp",true))
        {
            if(this.ClientIp == null) {

                this.ClientIp = "FETCH";

            } else {


            }
        }
        else if (this.ClientIp != null && ec.Excludes("clientIp",true))
        {
            this.ClientIp = null;
        }
        //      C# -> System.String? DetectionDescription
        // GraphQL -> detectionDescription: String! (scalar)
        if (ec.Includes("detectionDescription",true))
        {
            if(this.DetectionDescription == null) {

                this.DetectionDescription = "FETCH";

            } else {


            }
        }
        else if (this.DetectionDescription != null && ec.Excludes("detectionDescription",true))
        {
            this.DetectionDescription = null;
        }
        //      C# -> System.String? DetectionName
        // GraphQL -> detectionName: String! (scalar)
        if (ec.Includes("detectionName",true))
        {
            if(this.DetectionName == null) {

                this.DetectionName = "FETCH";

            } else {


            }
        }
        else if (this.DetectionName != null && ec.Excludes("detectionName",true))
        {
            this.DetectionName = null;
        }
        //      C# -> DateTime? DetectionTime
        // GraphQL -> detectionTime: DateTime (scalar)
        if (ec.Includes("detectionTime",true))
        {
            if(this.DetectionTime == null) {

                this.DetectionTime = new DateTime();

            } else {


            }
        }
        else if (this.DetectionTime != null && ec.Excludes("detectionTime",true))
        {
            this.DetectionTime = null;
        }
        //      C# -> System.String? EventType
        // GraphQL -> eventType: String! (scalar)
        if (ec.Includes("eventType",true))
        {
            if(this.EventType == null) {

                this.EventType = "FETCH";

            } else {


            }
        }
        else if (this.EventType != null && ec.Excludes("eventType",true))
        {
            this.EventType = null;
        }
        //      C# -> System.String? EventUuid
        // GraphQL -> eventUuid: String! (scalar)
        if (ec.Includes("eventUuid",true))
        {
            if(this.EventUuid == null) {

                this.EventUuid = "FETCH";

            } else {


            }
        }
        else if (this.EventUuid != null && ec.Excludes("eventUuid",true))
        {
            this.EventUuid = null;
        }
        //      C# -> System.String? MitreTactic
        // GraphQL -> mitreTactic: String! (scalar)
        if (ec.Includes("mitreTactic",true))
        {
            if(this.MitreTactic == null) {

                this.MitreTactic = "FETCH";

            } else {


            }
        }
        else if (this.MitreTactic != null && ec.Excludes("mitreTactic",true))
        {
            this.MitreTactic = null;
        }
        //      C# -> System.String? OktaUserId
        // GraphQL -> oktaUserId: String! (scalar)
        if (ec.Includes("oktaUserId",true))
        {
            if(this.OktaUserId == null) {

                this.OktaUserId = "FETCH";

            } else {


            }
        }
        else if (this.OktaUserId != null && ec.Excludes("oktaUserId",true))
        {
            this.OktaUserId = null;
        }
        //      C# -> System.String? PolicyDisplayName
        // GraphQL -> policyDisplayName: String! (scalar)
        if (ec.Includes("policyDisplayName",true))
        {
            if(this.PolicyDisplayName == null) {

                this.PolicyDisplayName = "FETCH";

            } else {


            }
        }
        else if (this.PolicyDisplayName != null && ec.Excludes("policyDisplayName",true))
        {
            this.PolicyDisplayName = null;
        }
        //      C# -> System.String? RiskLevel
        // GraphQL -> riskLevel: String! (scalar)
        if (ec.Includes("riskLevel",true))
        {
            if(this.RiskLevel == null) {

                this.RiskLevel = "FETCH";

            } else {


            }
        }
        else if (this.RiskLevel != null && ec.Excludes("riskLevel",true))
        {
            this.RiskLevel = null;
        }
        //      C# -> System.String? RiskReasons
        // GraphQL -> riskReasons: String! (scalar)
        if (ec.Includes("riskReasons",true))
        {
            if(this.RiskReasons == null) {

                this.RiskReasons = "FETCH";

            } else {


            }
        }
        else if (this.RiskReasons != null && ec.Excludes("riskReasons",true))
        {
            this.RiskReasons = null;
        }
        //      C# -> System.String? SystemLogUrl
        // GraphQL -> systemLogUrl: String! (scalar)
        if (ec.Includes("systemLogUrl",true))
        {
            if(this.SystemLogUrl == null) {

                this.SystemLogUrl = "FETCH";

            } else {


            }
        }
        else if (this.SystemLogUrl != null && ec.Excludes("systemLogUrl",true))
        {
            this.SystemLogUrl = null;
        }
        //      C# -> System.String? UserAlternateId
        // GraphQL -> userAlternateId: String! (scalar)
        if (ec.Includes("userAlternateId",true))
        {
            if(this.UserAlternateId == null) {

                this.UserAlternateId = "FETCH";

            } else {


            }
        }
        else if (this.UserAlternateId != null && ec.Excludes("userAlternateId",true))
        {
            this.UserAlternateId = null;
        }
        //      C# -> System.String? UserDisplayName
        // GraphQL -> userDisplayName: String! (scalar)
        if (ec.Includes("userDisplayName",true))
        {
            if(this.UserDisplayName == null) {

                this.UserDisplayName = "FETCH";

            } else {


            }
        }
        else if (this.UserDisplayName != null && ec.Excludes("userDisplayName",true))
        {
            this.UserDisplayName = null;
        }
        //      C# -> System.String? UserDomainFid
        // GraphQL -> userDomainFid: String! (scalar)
        if (ec.Includes("userDomainFid",true))
        {
            if(this.UserDomainFid == null) {

                this.UserDomainFid = "FETCH";

            } else {


            }
        }
        else if (this.UserDomainFid != null && ec.Excludes("userDomainFid",true))
        {
            this.UserDomainFid = null;
        }
    }


    #endregion

    } // class OktaItpViolationDetails
    
    #endregion

    public static class ListOktaItpViolationDetailsExtensions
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
            this List<OktaItpViolationDetails> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaItpViolationDetails> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaItpViolationDetails> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaItpViolationDetails());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaItpViolationDetails> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types