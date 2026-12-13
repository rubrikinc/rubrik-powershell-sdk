// AgentCloudPolicyScope.cs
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
    #region AgentCloudPolicyScope
    public class AgentCloudPolicyScope: BaseType
    {
        #region members

        //      C# -> AgentCloudAgentScopeTarget? Agents
        // GraphQL -> agents: AgentCloudAgentScopeTarget (type)
        [JsonProperty("agents")]
        public AgentCloudAgentScopeTarget? Agents { get; set; }

        //      C# -> AgentCloudConnectionScopeTarget? Connections
        // GraphQL -> connections: AgentCloudConnectionScopeTarget (type)
        [JsonProperty("connections")]
        public AgentCloudConnectionScopeTarget? Connections { get; set; }

        //      C# -> AgentCloudToolScopeTarget? Tools
        // GraphQL -> tools: AgentCloudToolScopeTarget (type)
        [JsonProperty("tools")]
        public AgentCloudToolScopeTarget? Tools { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudPolicyScope";
    }

    public AgentCloudPolicyScope Set(
        AgentCloudAgentScopeTarget? Agents = null,
        AgentCloudConnectionScopeTarget? Connections = null,
        AgentCloudToolScopeTarget? Tools = null
    ) 
    {
        if ( Agents != null ) {
            this.Agents = Agents;
        }
        if ( Connections != null ) {
            this.Connections = Connections;
        }
        if ( Tools != null ) {
            this.Tools = Tools;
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
        //      C# -> AgentCloudAgentScopeTarget? Agents
        // GraphQL -> agents: AgentCloudAgentScopeTarget (type)
        if (this.Agents != null) {
            var fspec = this.Agents.AsFieldSpec(conf.Child("agents"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "agents" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AgentCloudConnectionScopeTarget? Connections
        // GraphQL -> connections: AgentCloudConnectionScopeTarget (type)
        if (this.Connections != null) {
            var fspec = this.Connections.AsFieldSpec(conf.Child("connections"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "connections" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AgentCloudToolScopeTarget? Tools
        // GraphQL -> tools: AgentCloudToolScopeTarget (type)
        if (this.Tools != null) {
            var fspec = this.Tools.AsFieldSpec(conf.Child("tools"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "tools" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AgentCloudAgentScopeTarget? Agents
        // GraphQL -> agents: AgentCloudAgentScopeTarget (type)
        if (ec.Includes("agents",false))
        {
            if(this.Agents == null) {

                this.Agents = new AgentCloudAgentScopeTarget();
                this.Agents.ApplyExploratoryFieldSpec(ec.NewChild("agents"));

            } else {

                this.Agents.ApplyExploratoryFieldSpec(ec.NewChild("agents"));

            }
        }
        else if (this.Agents != null && ec.Excludes("agents",false))
        {
            this.Agents = null;
        }
        //      C# -> AgentCloudConnectionScopeTarget? Connections
        // GraphQL -> connections: AgentCloudConnectionScopeTarget (type)
        if (ec.Includes("connections",false))
        {
            if(this.Connections == null) {

                this.Connections = new AgentCloudConnectionScopeTarget();
                this.Connections.ApplyExploratoryFieldSpec(ec.NewChild("connections"));

            } else {

                this.Connections.ApplyExploratoryFieldSpec(ec.NewChild("connections"));

            }
        }
        else if (this.Connections != null && ec.Excludes("connections",false))
        {
            this.Connections = null;
        }
        //      C# -> AgentCloudToolScopeTarget? Tools
        // GraphQL -> tools: AgentCloudToolScopeTarget (type)
        if (ec.Includes("tools",false))
        {
            if(this.Tools == null) {

                this.Tools = new AgentCloudToolScopeTarget();
                this.Tools.ApplyExploratoryFieldSpec(ec.NewChild("tools"));

            } else {

                this.Tools.ApplyExploratoryFieldSpec(ec.NewChild("tools"));

            }
        }
        else if (this.Tools != null && ec.Excludes("tools",false))
        {
            this.Tools = null;
        }
    }


    #endregion

    } // class AgentCloudPolicyScope
    
    #endregion

    public static class ListAgentCloudPolicyScopeExtensions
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
            this List<AgentCloudPolicyScope> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudPolicyScope> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudPolicyScope> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudPolicyScope());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudPolicyScope> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types