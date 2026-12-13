// OktaEventHook.cs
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
    #region OktaEventHook
 
    public class OktaEventHook: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaHookAuthentication? Authentication
        // GraphQL -> authentication: OktaHookAuthentication! (enum)
        [JsonProperty("authentication")]
        public OktaHookAuthentication? Authentication { get; set; }

        //      C# -> OktaEventHookStatus? Status
        // GraphQL -> status: OktaEventHookStatus! (enum)
        [JsonProperty("status")]
        public OktaEventHookStatus? Status { get; set; }

        //      C# -> OktaEventHookVerificationStatus? VerificationStatus
        // GraphQL -> verificationStatus: OktaEventHookVerificationStatus! (enum)
        [JsonProperty("verificationStatus")]
        public OktaEventHookVerificationStatus? VerificationStatus { get; set; }

        //      C# -> System.Int32? CustomHeaderCount
        // GraphQL -> customHeaderCount: Int! (scalar)
        [JsonProperty("customHeaderCount")]
        public System.Int32? CustomHeaderCount { get; set; }

        //      C# -> System.String? EndpointUrl
        // GraphQL -> endpointUrl: String! (scalar)
        [JsonProperty("endpointUrl")]
        public System.String? EndpointUrl { get; set; }

        //      C# -> System.String? FirstSubscribedEventName
        // GraphQL -> firstSubscribedEventName: String (scalar)
        [JsonProperty("firstSubscribedEventName")]
        public System.String? FirstSubscribedEventName { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? SubscribedEventCount
        // GraphQL -> subscribedEventCount: Int! (scalar)
        [JsonProperty("subscribedEventCount")]
        public System.Int32? SubscribedEventCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaEventHook";
    }

    public OktaEventHook Set(
        OktaHookAuthentication? Authentication = null,
        OktaEventHookStatus? Status = null,
        OktaEventHookVerificationStatus? VerificationStatus = null,
        System.Int32? CustomHeaderCount = null,
        System.String? EndpointUrl = null,
        System.String? FirstSubscribedEventName = null,
        System.String? Id = null,
        System.String? Name = null,
        System.Int32? SubscribedEventCount = null
    ) 
    {
        if ( Authentication != null ) {
            this.Authentication = Authentication;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( VerificationStatus != null ) {
            this.VerificationStatus = VerificationStatus;
        }
        if ( CustomHeaderCount != null ) {
            this.CustomHeaderCount = CustomHeaderCount;
        }
        if ( EndpointUrl != null ) {
            this.EndpointUrl = EndpointUrl;
        }
        if ( FirstSubscribedEventName != null ) {
            this.FirstSubscribedEventName = FirstSubscribedEventName;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( SubscribedEventCount != null ) {
            this.SubscribedEventCount = SubscribedEventCount;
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
        //      C# -> OktaHookAuthentication? Authentication
        // GraphQL -> authentication: OktaHookAuthentication! (enum)
        if (this.Authentication != null) {
            if (conf.Flat) {
                s += conf.Prefix + "authentication\n" ;
            } else {
                s += ind + "authentication\n" ;
            }
        }
        //      C# -> OktaEventHookStatus? Status
        // GraphQL -> status: OktaEventHookStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> OktaEventHookVerificationStatus? VerificationStatus
        // GraphQL -> verificationStatus: OktaEventHookVerificationStatus! (enum)
        if (this.VerificationStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "verificationStatus\n" ;
            } else {
                s += ind + "verificationStatus\n" ;
            }
        }
        //      C# -> System.Int32? CustomHeaderCount
        // GraphQL -> customHeaderCount: Int! (scalar)
        if (this.CustomHeaderCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "customHeaderCount\n" ;
            } else {
                s += ind + "customHeaderCount\n" ;
            }
        }
        //      C# -> System.String? EndpointUrl
        // GraphQL -> endpointUrl: String! (scalar)
        if (this.EndpointUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "endpointUrl\n" ;
            } else {
                s += ind + "endpointUrl\n" ;
            }
        }
        //      C# -> System.String? FirstSubscribedEventName
        // GraphQL -> firstSubscribedEventName: String (scalar)
        if (this.FirstSubscribedEventName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "firstSubscribedEventName\n" ;
            } else {
                s += ind + "firstSubscribedEventName\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> System.Int32? SubscribedEventCount
        // GraphQL -> subscribedEventCount: Int! (scalar)
        if (this.SubscribedEventCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "subscribedEventCount\n" ;
            } else {
                s += ind + "subscribedEventCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaHookAuthentication? Authentication
        // GraphQL -> authentication: OktaHookAuthentication! (enum)
        if (ec.Includes("authentication",true))
        {
            if(this.Authentication == null) {

                this.Authentication = new OktaHookAuthentication();

            } else {


            }
        }
        else if (this.Authentication != null && ec.Excludes("authentication",true))
        {
            this.Authentication = null;
        }
        //      C# -> OktaEventHookStatus? Status
        // GraphQL -> status: OktaEventHookStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaEventHookStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> OktaEventHookVerificationStatus? VerificationStatus
        // GraphQL -> verificationStatus: OktaEventHookVerificationStatus! (enum)
        if (ec.Includes("verificationStatus",true))
        {
            if(this.VerificationStatus == null) {

                this.VerificationStatus = new OktaEventHookVerificationStatus();

            } else {


            }
        }
        else if (this.VerificationStatus != null && ec.Excludes("verificationStatus",true))
        {
            this.VerificationStatus = null;
        }
        //      C# -> System.Int32? CustomHeaderCount
        // GraphQL -> customHeaderCount: Int! (scalar)
        if (ec.Includes("customHeaderCount",true))
        {
            if(this.CustomHeaderCount == null) {

                this.CustomHeaderCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.CustomHeaderCount != null && ec.Excludes("customHeaderCount",true))
        {
            this.CustomHeaderCount = null;
        }
        //      C# -> System.String? EndpointUrl
        // GraphQL -> endpointUrl: String! (scalar)
        if (ec.Includes("endpointUrl",true))
        {
            if(this.EndpointUrl == null) {

                this.EndpointUrl = "FETCH";

            } else {


            }
        }
        else if (this.EndpointUrl != null && ec.Excludes("endpointUrl",true))
        {
            this.EndpointUrl = null;
        }
        //      C# -> System.String? FirstSubscribedEventName
        // GraphQL -> firstSubscribedEventName: String (scalar)
        if (ec.Includes("firstSubscribedEventName",true))
        {
            if(this.FirstSubscribedEventName == null) {

                this.FirstSubscribedEventName = "FETCH";

            } else {


            }
        }
        else if (this.FirstSubscribedEventName != null && ec.Excludes("firstSubscribedEventName",true))
        {
            this.FirstSubscribedEventName = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (ec.Includes("id",true))
        {
            if(this.Id == null) {

                this.Id = "FETCH";

            } else {


            }
        }
        else if (this.Id != null && ec.Excludes("id",true))
        {
            this.Id = null;
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (ec.Includes("name",true))
        {
            if(this.Name == null) {

                this.Name = "FETCH";

            } else {


            }
        }
        else if (this.Name != null && ec.Excludes("name",true))
        {
            this.Name = null;
        }
        //      C# -> System.Int32? SubscribedEventCount
        // GraphQL -> subscribedEventCount: Int! (scalar)
        if (ec.Includes("subscribedEventCount",true))
        {
            if(this.SubscribedEventCount == null) {

                this.SubscribedEventCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.SubscribedEventCount != null && ec.Excludes("subscribedEventCount",true))
        {
            this.SubscribedEventCount = null;
        }
    }


    #endregion

    } // class OktaEventHook
    
    #endregion

    public static class ListOktaEventHookExtensions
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
            this List<OktaEventHook> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaEventHook> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaEventHook> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaEventHook());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaEventHook> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types