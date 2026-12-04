// RunCertificateRotationPrechecksReply.cs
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
    #region RunCertificateRotationPrechecksReply
    public class RunCertificateRotationPrechecksReply: BaseType
    {
        #region members

        //      C# -> System.Int32? ManagedExternallyCount
        // GraphQL -> managedExternallyCount: Int! (scalar)
        [JsonProperty("managedExternallyCount")]
        public System.Int32? ManagedExternallyCount { get; set; }

        //      C# -> System.Int32? NonRenewableCertCount
        // GraphQL -> nonRenewableCertCount: Int! (scalar)
        [JsonProperty("nonRenewableCertCount")]
        public System.Int32? NonRenewableCertCount { get; set; }

        //      C# -> System.Int32? RenewableCertCount
        // GraphQL -> renewableCertCount: Int! (scalar)
        [JsonProperty("renewableCertCount")]
        public System.Int32? RenewableCertCount { get; set; }

        //      C# -> System.Int32? SecondaryClustersOldCdmCount
        // GraphQL -> secondaryClustersOldCdmCount: Int! (scalar)
        [JsonProperty("secondaryClustersOldCdmCount")]
        public System.Int32? SecondaryClustersOldCdmCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "RunCertificateRotationPrechecksReply";
    }

    public RunCertificateRotationPrechecksReply Set(
        System.Int32? ManagedExternallyCount = null,
        System.Int32? NonRenewableCertCount = null,
        System.Int32? RenewableCertCount = null,
        System.Int32? SecondaryClustersOldCdmCount = null
    ) 
    {
        if ( ManagedExternallyCount != null ) {
            this.ManagedExternallyCount = ManagedExternallyCount;
        }
        if ( NonRenewableCertCount != null ) {
            this.NonRenewableCertCount = NonRenewableCertCount;
        }
        if ( RenewableCertCount != null ) {
            this.RenewableCertCount = RenewableCertCount;
        }
        if ( SecondaryClustersOldCdmCount != null ) {
            this.SecondaryClustersOldCdmCount = SecondaryClustersOldCdmCount;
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
        //      C# -> System.Int32? ManagedExternallyCount
        // GraphQL -> managedExternallyCount: Int! (scalar)
        if (this.ManagedExternallyCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "managedExternallyCount\n" ;
            } else {
                s += ind + "managedExternallyCount\n" ;
            }
        }
        //      C# -> System.Int32? NonRenewableCertCount
        // GraphQL -> nonRenewableCertCount: Int! (scalar)
        if (this.NonRenewableCertCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "nonRenewableCertCount\n" ;
            } else {
                s += ind + "nonRenewableCertCount\n" ;
            }
        }
        //      C# -> System.Int32? RenewableCertCount
        // GraphQL -> renewableCertCount: Int! (scalar)
        if (this.RenewableCertCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "renewableCertCount\n" ;
            } else {
                s += ind + "renewableCertCount\n" ;
            }
        }
        //      C# -> System.Int32? SecondaryClustersOldCdmCount
        // GraphQL -> secondaryClustersOldCdmCount: Int! (scalar)
        if (this.SecondaryClustersOldCdmCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "secondaryClustersOldCdmCount\n" ;
            } else {
                s += ind + "secondaryClustersOldCdmCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? ManagedExternallyCount
        // GraphQL -> managedExternallyCount: Int! (scalar)
        if (ec.Includes("managedExternallyCount",true))
        {
            if(this.ManagedExternallyCount == null) {

                this.ManagedExternallyCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ManagedExternallyCount != null && ec.Excludes("managedExternallyCount",true))
        {
            this.ManagedExternallyCount = null;
        }
        //      C# -> System.Int32? NonRenewableCertCount
        // GraphQL -> nonRenewableCertCount: Int! (scalar)
        if (ec.Includes("nonRenewableCertCount",true))
        {
            if(this.NonRenewableCertCount == null) {

                this.NonRenewableCertCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.NonRenewableCertCount != null && ec.Excludes("nonRenewableCertCount",true))
        {
            this.NonRenewableCertCount = null;
        }
        //      C# -> System.Int32? RenewableCertCount
        // GraphQL -> renewableCertCount: Int! (scalar)
        if (ec.Includes("renewableCertCount",true))
        {
            if(this.RenewableCertCount == null) {

                this.RenewableCertCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.RenewableCertCount != null && ec.Excludes("renewableCertCount",true))
        {
            this.RenewableCertCount = null;
        }
        //      C# -> System.Int32? SecondaryClustersOldCdmCount
        // GraphQL -> secondaryClustersOldCdmCount: Int! (scalar)
        if (ec.Includes("secondaryClustersOldCdmCount",true))
        {
            if(this.SecondaryClustersOldCdmCount == null) {

                this.SecondaryClustersOldCdmCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.SecondaryClustersOldCdmCount != null && ec.Excludes("secondaryClustersOldCdmCount",true))
        {
            this.SecondaryClustersOldCdmCount = null;
        }
    }


    #endregion

    } // class RunCertificateRotationPrechecksReply
    
    #endregion

    public static class ListRunCertificateRotationPrechecksReplyExtensions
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
            this List<RunCertificateRotationPrechecksReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<RunCertificateRotationPrechecksReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<RunCertificateRotationPrechecksReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new RunCertificateRotationPrechecksReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<RunCertificateRotationPrechecksReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types