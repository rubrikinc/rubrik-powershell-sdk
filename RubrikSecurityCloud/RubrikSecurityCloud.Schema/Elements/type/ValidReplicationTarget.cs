// ValidReplicationTarget.cs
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
    #region ValidReplicationTarget
    public class ValidReplicationTarget: BaseType
    {
        #region members

        //      C# -> System.String? AccountName
        // GraphQL -> accountName: String! (scalar)
        [JsonProperty("accountName")]
        public System.String? AccountName { get; set; }

        //      C# -> System.String? ApiVersion
        // GraphQL -> apiVersion: String! (scalar)
        [JsonProperty("apiVersion")]
        public System.String? ApiVersion { get; set; }

        //      C# -> System.Boolean? IsAirGapped
        // GraphQL -> isAirGapped: Boolean! (scalar)
        [JsonProperty("isAirGapped")]
        public System.Boolean? IsAirGapped { get; set; }

        //      C# -> System.Boolean? IsConnected
        // GraphQL -> isConnected: Boolean! (scalar)
        [JsonProperty("isConnected")]
        public System.Boolean? IsConnected { get; set; }

        //      C# -> System.Boolean? IsCrossAccount
        // GraphQL -> isCrossAccount: Boolean! (scalar)
        [JsonProperty("isCrossAccount")]
        public System.Boolean? IsCrossAccount { get; set; }

        //      C# -> System.Boolean? IsSharedCluster
        // GraphQL -> isSharedCluster: Boolean (scalar)
        [JsonProperty("isSharedCluster")]
        public System.Boolean? IsSharedCluster { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? Uuid
        // GraphQL -> uuid: UUID! (scalar)
        [JsonProperty("uuid")]
        public System.String? Uuid { get; set; }

        //      C# -> System.String? Version
        // GraphQL -> version: String! (scalar)
        [JsonProperty("version")]
        public System.String? Version { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ValidReplicationTarget";
    }

    public ValidReplicationTarget Set(
        System.String? AccountName = null,
        System.String? ApiVersion = null,
        System.Boolean? IsAirGapped = null,
        System.Boolean? IsConnected = null,
        System.Boolean? IsCrossAccount = null,
        System.Boolean? IsSharedCluster = null,
        System.String? Name = null,
        System.String? Uuid = null,
        System.String? Version = null
    ) 
    {
        if ( AccountName != null ) {
            this.AccountName = AccountName;
        }
        if ( ApiVersion != null ) {
            this.ApiVersion = ApiVersion;
        }
        if ( IsAirGapped != null ) {
            this.IsAirGapped = IsAirGapped;
        }
        if ( IsConnected != null ) {
            this.IsConnected = IsConnected;
        }
        if ( IsCrossAccount != null ) {
            this.IsCrossAccount = IsCrossAccount;
        }
        if ( IsSharedCluster != null ) {
            this.IsSharedCluster = IsSharedCluster;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( Uuid != null ) {
            this.Uuid = Uuid;
        }
        if ( Version != null ) {
            this.Version = Version;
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
        //      C# -> System.String? AccountName
        // GraphQL -> accountName: String! (scalar)
        if (this.AccountName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "accountName\n" ;
            } else {
                s += ind + "accountName\n" ;
            }
        }
        //      C# -> System.String? ApiVersion
        // GraphQL -> apiVersion: String! (scalar)
        if (this.ApiVersion != null) {
            if (conf.Flat) {
                s += conf.Prefix + "apiVersion\n" ;
            } else {
                s += ind + "apiVersion\n" ;
            }
        }
        //      C# -> System.Boolean? IsAirGapped
        // GraphQL -> isAirGapped: Boolean! (scalar)
        if (this.IsAirGapped != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isAirGapped\n" ;
            } else {
                s += ind + "isAirGapped\n" ;
            }
        }
        //      C# -> System.Boolean? IsConnected
        // GraphQL -> isConnected: Boolean! (scalar)
        if (this.IsConnected != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isConnected\n" ;
            } else {
                s += ind + "isConnected\n" ;
            }
        }
        //      C# -> System.Boolean? IsCrossAccount
        // GraphQL -> isCrossAccount: Boolean! (scalar)
        if (this.IsCrossAccount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isCrossAccount\n" ;
            } else {
                s += ind + "isCrossAccount\n" ;
            }
        }
        //      C# -> System.Boolean? IsSharedCluster
        // GraphQL -> isSharedCluster: Boolean (scalar)
        if (this.IsSharedCluster != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isSharedCluster\n" ;
            } else {
                s += ind + "isSharedCluster\n" ;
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
        //      C# -> System.String? Uuid
        // GraphQL -> uuid: UUID! (scalar)
        if (this.Uuid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "uuid\n" ;
            } else {
                s += ind + "uuid\n" ;
            }
        }
        //      C# -> System.String? Version
        // GraphQL -> version: String! (scalar)
        if (this.Version != null) {
            if (conf.Flat) {
                s += conf.Prefix + "version\n" ;
            } else {
                s += ind + "version\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? AccountName
        // GraphQL -> accountName: String! (scalar)
        if (ec.Includes("accountName",true))
        {
            if(this.AccountName == null) {

                this.AccountName = "FETCH";

            } else {


            }
        }
        else if (this.AccountName != null && ec.Excludes("accountName",true))
        {
            this.AccountName = null;
        }
        //      C# -> System.String? ApiVersion
        // GraphQL -> apiVersion: String! (scalar)
        if (ec.Includes("apiVersion",true))
        {
            if(this.ApiVersion == null) {

                this.ApiVersion = "FETCH";

            } else {


            }
        }
        else if (this.ApiVersion != null && ec.Excludes("apiVersion",true))
        {
            this.ApiVersion = null;
        }
        //      C# -> System.Boolean? IsAirGapped
        // GraphQL -> isAirGapped: Boolean! (scalar)
        if (ec.Includes("isAirGapped",true))
        {
            if(this.IsAirGapped == null) {

                this.IsAirGapped = true;

            } else {


            }
        }
        else if (this.IsAirGapped != null && ec.Excludes("isAirGapped",true))
        {
            this.IsAirGapped = null;
        }
        //      C# -> System.Boolean? IsConnected
        // GraphQL -> isConnected: Boolean! (scalar)
        if (ec.Includes("isConnected",true))
        {
            if(this.IsConnected == null) {

                this.IsConnected = true;

            } else {


            }
        }
        else if (this.IsConnected != null && ec.Excludes("isConnected",true))
        {
            this.IsConnected = null;
        }
        //      C# -> System.Boolean? IsCrossAccount
        // GraphQL -> isCrossAccount: Boolean! (scalar)
        if (ec.Includes("isCrossAccount",true))
        {
            if(this.IsCrossAccount == null) {

                this.IsCrossAccount = true;

            } else {


            }
        }
        else if (this.IsCrossAccount != null && ec.Excludes("isCrossAccount",true))
        {
            this.IsCrossAccount = null;
        }
        //      C# -> System.Boolean? IsSharedCluster
        // GraphQL -> isSharedCluster: Boolean (scalar)
        if (ec.Includes("isSharedCluster",true))
        {
            if(this.IsSharedCluster == null) {

                this.IsSharedCluster = true;

            } else {


            }
        }
        else if (this.IsSharedCluster != null && ec.Excludes("isSharedCluster",true))
        {
            this.IsSharedCluster = null;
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
        //      C# -> System.String? Uuid
        // GraphQL -> uuid: UUID! (scalar)
        if (ec.Includes("uuid",true))
        {
            if(this.Uuid == null) {

                this.Uuid = "FETCH";

            } else {


            }
        }
        else if (this.Uuid != null && ec.Excludes("uuid",true))
        {
            this.Uuid = null;
        }
        //      C# -> System.String? Version
        // GraphQL -> version: String! (scalar)
        if (ec.Includes("version",true))
        {
            if(this.Version == null) {

                this.Version = "FETCH";

            } else {


            }
        }
        else if (this.Version != null && ec.Excludes("version",true))
        {
            this.Version = null;
        }
    }


    #endregion

    } // class ValidReplicationTarget
    
    #endregion

    public static class ListValidReplicationTargetExtensions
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
            this List<ValidReplicationTarget> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ValidReplicationTarget> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ValidReplicationTarget> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ValidReplicationTarget());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ValidReplicationTarget> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types