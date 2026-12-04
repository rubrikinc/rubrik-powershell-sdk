// AgentCloudPolicyFramework.cs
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
    #region AgentCloudPolicyFramework
    public class AgentCloudPolicyFramework: BaseType
    {
        #region members

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? SourceUrl
        // GraphQL -> sourceUrl: URL (scalar)
        [JsonProperty("sourceUrl")]
        public System.String? SourceUrl { get; set; }

        //      C# -> List<AgentCloudFrameworkControl>? Controls
        // GraphQL -> controls: [AgentCloudFrameworkControl!]! (type)
        [JsonProperty("controls")]
        public List<AgentCloudFrameworkControl>? Controls { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudPolicyFramework";
    }

    public AgentCloudPolicyFramework Set(
        System.String? Description = null,
        System.String? Name = null,
        System.String? SourceUrl = null,
        List<AgentCloudFrameworkControl>? Controls = null
    ) 
    {
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( SourceUrl != null ) {
            this.SourceUrl = SourceUrl;
        }
        if ( Controls != null ) {
            this.Controls = Controls;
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
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (this.Description != null) {
            if (conf.Flat) {
                s += conf.Prefix + "description\n" ;
            } else {
                s += ind + "description\n" ;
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
        //      C# -> System.String? SourceUrl
        // GraphQL -> sourceUrl: URL (scalar)
        if (this.SourceUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sourceUrl\n" ;
            } else {
                s += ind + "sourceUrl\n" ;
            }
        }
        //      C# -> List<AgentCloudFrameworkControl>? Controls
        // GraphQL -> controls: [AgentCloudFrameworkControl!]! (type)
        if (this.Controls != null) {
            var fspec = this.Controls.AsFieldSpec(conf.Child("controls"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "controls" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (ec.Includes("description",true))
        {
            if(this.Description == null) {

                this.Description = "FETCH";

            } else {


            }
        }
        else if (this.Description != null && ec.Excludes("description",true))
        {
            this.Description = null;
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
        //      C# -> System.String? SourceUrl
        // GraphQL -> sourceUrl: URL (scalar)
        if (ec.Includes("sourceUrl",true))
        {
            if(this.SourceUrl == null) {

                this.SourceUrl = "FETCH";

            } else {


            }
        }
        else if (this.SourceUrl != null && ec.Excludes("sourceUrl",true))
        {
            this.SourceUrl = null;
        }
        //      C# -> List<AgentCloudFrameworkControl>? Controls
        // GraphQL -> controls: [AgentCloudFrameworkControl!]! (type)
        if (ec.Includes("controls",false))
        {
            if(this.Controls == null) {

                this.Controls = new List<AgentCloudFrameworkControl>();
                this.Controls.ApplyExploratoryFieldSpec(ec.NewChild("controls"));

            } else {

                this.Controls.ApplyExploratoryFieldSpec(ec.NewChild("controls"));

            }
        }
        else if (this.Controls != null && ec.Excludes("controls",false))
        {
            this.Controls = null;
        }
    }


    #endregion

    } // class AgentCloudPolicyFramework
    
    #endregion

    public static class ListAgentCloudPolicyFrameworkExtensions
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
            this List<AgentCloudPolicyFramework> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudPolicyFramework> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudPolicyFramework> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudPolicyFramework());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudPolicyFramework> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types