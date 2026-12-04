// GcpListAllProjectsForOauthReply.cs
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
    #region GcpListAllProjectsForOauthReply
    public class GcpListAllProjectsForOauthReply: BaseType
    {
        #region members

        //      C# -> System.Boolean? IsTruncated
        // GraphQL -> isTruncated: Boolean! (scalar)
        [JsonProperty("isTruncated")]
        public System.Boolean? IsTruncated { get; set; }

        //      C# -> List<GcpProject>? Projects
        // GraphQL -> projects: [GcpProject!]! (type)
        [JsonProperty("projects")]
        public List<GcpProject>? Projects { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpListAllProjectsForOauthReply";
    }

    public GcpListAllProjectsForOauthReply Set(
        System.Boolean? IsTruncated = null,
        List<GcpProject>? Projects = null
    ) 
    {
        if ( IsTruncated != null ) {
            this.IsTruncated = IsTruncated;
        }
        if ( Projects != null ) {
            this.Projects = Projects;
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
        //      C# -> System.Boolean? IsTruncated
        // GraphQL -> isTruncated: Boolean! (scalar)
        if (this.IsTruncated != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isTruncated\n" ;
            } else {
                s += ind + "isTruncated\n" ;
            }
        }
        //      C# -> List<GcpProject>? Projects
        // GraphQL -> projects: [GcpProject!]! (type)
        if (this.Projects != null) {
            var fspec = this.Projects.AsFieldSpec(conf.Child("projects"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "projects" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Boolean? IsTruncated
        // GraphQL -> isTruncated: Boolean! (scalar)
        if (ec.Includes("isTruncated",true))
        {
            if(this.IsTruncated == null) {

                this.IsTruncated = true;

            } else {


            }
        }
        else if (this.IsTruncated != null && ec.Excludes("isTruncated",true))
        {
            this.IsTruncated = null;
        }
        //      C# -> List<GcpProject>? Projects
        // GraphQL -> projects: [GcpProject!]! (type)
        if (ec.Includes("projects",false))
        {
            if(this.Projects == null) {

                this.Projects = new List<GcpProject>();
                this.Projects.ApplyExploratoryFieldSpec(ec.NewChild("projects"));

            } else {

                this.Projects.ApplyExploratoryFieldSpec(ec.NewChild("projects"));

            }
        }
        else if (this.Projects != null && ec.Excludes("projects",false))
        {
            this.Projects = null;
        }
    }


    #endregion

    } // class GcpListAllProjectsForOauthReply
    
    #endregion

    public static class ListGcpListAllProjectsForOauthReplyExtensions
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
            this List<GcpListAllProjectsForOauthReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpListAllProjectsForOauthReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpListAllProjectsForOauthReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpListAllProjectsForOauthReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpListAllProjectsForOauthReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types