// AgentCloudBlockMessage.cs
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
    #region AgentCloudBlockMessage
    public class AgentCloudBlockMessage: BaseType
    {
        #region members

        //      C# -> AgentCloudBlockMessageDisclosure? Disclosure
        // GraphQL -> disclosure: AgentCloudBlockMessageDisclosure! (enum)
        [JsonProperty("disclosure")]
        public AgentCloudBlockMessageDisclosure? Disclosure { get; set; }

        //      C# -> System.String? CustomMessage
        // GraphQL -> customMessage: String (scalar)
        [JsonProperty("customMessage")]
        public System.String? CustomMessage { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudBlockMessage";
    }

    public AgentCloudBlockMessage Set(
        AgentCloudBlockMessageDisclosure? Disclosure = null,
        System.String? CustomMessage = null
    ) 
    {
        if ( Disclosure != null ) {
            this.Disclosure = Disclosure;
        }
        if ( CustomMessage != null ) {
            this.CustomMessage = CustomMessage;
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
        //      C# -> AgentCloudBlockMessageDisclosure? Disclosure
        // GraphQL -> disclosure: AgentCloudBlockMessageDisclosure! (enum)
        if (this.Disclosure != null) {
            if (conf.Flat) {
                s += conf.Prefix + "disclosure\n" ;
            } else {
                s += ind + "disclosure\n" ;
            }
        }
        //      C# -> System.String? CustomMessage
        // GraphQL -> customMessage: String (scalar)
        if (this.CustomMessage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "customMessage\n" ;
            } else {
                s += ind + "customMessage\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AgentCloudBlockMessageDisclosure? Disclosure
        // GraphQL -> disclosure: AgentCloudBlockMessageDisclosure! (enum)
        if (ec.Includes("disclosure",true))
        {
            if(this.Disclosure == null) {

                this.Disclosure = new AgentCloudBlockMessageDisclosure();

            } else {


            }
        }
        else if (this.Disclosure != null && ec.Excludes("disclosure",true))
        {
            this.Disclosure = null;
        }
        //      C# -> System.String? CustomMessage
        // GraphQL -> customMessage: String (scalar)
        if (ec.Includes("customMessage",true))
        {
            if(this.CustomMessage == null) {

                this.CustomMessage = "FETCH";

            } else {


            }
        }
        else if (this.CustomMessage != null && ec.Excludes("customMessage",true))
        {
            this.CustomMessage = null;
        }
    }


    #endregion

    } // class AgentCloudBlockMessage
    
    #endregion

    public static class ListAgentCloudBlockMessageExtensions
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
            this List<AgentCloudBlockMessage> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudBlockMessage> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudBlockMessage> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudBlockMessage());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudBlockMessage> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types