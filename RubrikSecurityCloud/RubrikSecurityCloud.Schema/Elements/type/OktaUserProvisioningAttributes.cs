// OktaUserProvisioningAttributes.cs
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
    #region OktaUserProvisioningAttributes
    public class OktaUserProvisioningAttributes: BaseType
    {
        #region members

        //      C# -> OktaProvisioningToggleStatus? CreateUsers
        // GraphQL -> createUsers: OktaProvisioningToggleStatus! (enum)
        [JsonProperty("createUsers")]
        public OktaProvisioningToggleStatus? CreateUsers { get; set; }

        //      C# -> OktaProvisioningToggleStatus? DeactivateUsers
        // GraphQL -> deactivateUsers: OktaProvisioningToggleStatus! (enum)
        [JsonProperty("deactivateUsers")]
        public OktaProvisioningToggleStatus? DeactivateUsers { get; set; }

        //      C# -> OktaProvisioningPasswordChange? PasswordChange
        // GraphQL -> passwordChange: OktaProvisioningPasswordChange! (enum)
        [JsonProperty("passwordChange")]
        public OktaProvisioningPasswordChange? PasswordChange { get; set; }

        //      C# -> OktaProvisioningPasswordSeed? PasswordSeed
        // GraphQL -> passwordSeed: OktaProvisioningPasswordSeed! (enum)
        [JsonProperty("passwordSeed")]
        public OktaProvisioningPasswordSeed? PasswordSeed { get; set; }

        //      C# -> OktaProvisioningToggleStatus? SyncPassword
        // GraphQL -> syncPassword: OktaProvisioningToggleStatus! (enum)
        [JsonProperty("syncPassword")]
        public OktaProvisioningToggleStatus? SyncPassword { get; set; }

        //      C# -> OktaProvisioningToggleStatus? UpdateUserAttributes
        // GraphQL -> updateUserAttributes: OktaProvisioningToggleStatus! (enum)
        [JsonProperty("updateUserAttributes")]
        public OktaProvisioningToggleStatus? UpdateUserAttributes { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaUserProvisioningAttributes";
    }

    public OktaUserProvisioningAttributes Set(
        OktaProvisioningToggleStatus? CreateUsers = null,
        OktaProvisioningToggleStatus? DeactivateUsers = null,
        OktaProvisioningPasswordChange? PasswordChange = null,
        OktaProvisioningPasswordSeed? PasswordSeed = null,
        OktaProvisioningToggleStatus? SyncPassword = null,
        OktaProvisioningToggleStatus? UpdateUserAttributes = null
    ) 
    {
        if ( CreateUsers != null ) {
            this.CreateUsers = CreateUsers;
        }
        if ( DeactivateUsers != null ) {
            this.DeactivateUsers = DeactivateUsers;
        }
        if ( PasswordChange != null ) {
            this.PasswordChange = PasswordChange;
        }
        if ( PasswordSeed != null ) {
            this.PasswordSeed = PasswordSeed;
        }
        if ( SyncPassword != null ) {
            this.SyncPassword = SyncPassword;
        }
        if ( UpdateUserAttributes != null ) {
            this.UpdateUserAttributes = UpdateUserAttributes;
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
        //      C# -> OktaProvisioningToggleStatus? CreateUsers
        // GraphQL -> createUsers: OktaProvisioningToggleStatus! (enum)
        if (this.CreateUsers != null) {
            if (conf.Flat) {
                s += conf.Prefix + "createUsers\n" ;
            } else {
                s += ind + "createUsers\n" ;
            }
        }
        //      C# -> OktaProvisioningToggleStatus? DeactivateUsers
        // GraphQL -> deactivateUsers: OktaProvisioningToggleStatus! (enum)
        if (this.DeactivateUsers != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deactivateUsers\n" ;
            } else {
                s += ind + "deactivateUsers\n" ;
            }
        }
        //      C# -> OktaProvisioningPasswordChange? PasswordChange
        // GraphQL -> passwordChange: OktaProvisioningPasswordChange! (enum)
        if (this.PasswordChange != null) {
            if (conf.Flat) {
                s += conf.Prefix + "passwordChange\n" ;
            } else {
                s += ind + "passwordChange\n" ;
            }
        }
        //      C# -> OktaProvisioningPasswordSeed? PasswordSeed
        // GraphQL -> passwordSeed: OktaProvisioningPasswordSeed! (enum)
        if (this.PasswordSeed != null) {
            if (conf.Flat) {
                s += conf.Prefix + "passwordSeed\n" ;
            } else {
                s += ind + "passwordSeed\n" ;
            }
        }
        //      C# -> OktaProvisioningToggleStatus? SyncPassword
        // GraphQL -> syncPassword: OktaProvisioningToggleStatus! (enum)
        if (this.SyncPassword != null) {
            if (conf.Flat) {
                s += conf.Prefix + "syncPassword\n" ;
            } else {
                s += ind + "syncPassword\n" ;
            }
        }
        //      C# -> OktaProvisioningToggleStatus? UpdateUserAttributes
        // GraphQL -> updateUserAttributes: OktaProvisioningToggleStatus! (enum)
        if (this.UpdateUserAttributes != null) {
            if (conf.Flat) {
                s += conf.Prefix + "updateUserAttributes\n" ;
            } else {
                s += ind + "updateUserAttributes\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaProvisioningToggleStatus? CreateUsers
        // GraphQL -> createUsers: OktaProvisioningToggleStatus! (enum)
        if (ec.Includes("createUsers",true))
        {
            if(this.CreateUsers == null) {

                this.CreateUsers = new OktaProvisioningToggleStatus();

            } else {


            }
        }
        else if (this.CreateUsers != null && ec.Excludes("createUsers",true))
        {
            this.CreateUsers = null;
        }
        //      C# -> OktaProvisioningToggleStatus? DeactivateUsers
        // GraphQL -> deactivateUsers: OktaProvisioningToggleStatus! (enum)
        if (ec.Includes("deactivateUsers",true))
        {
            if(this.DeactivateUsers == null) {

                this.DeactivateUsers = new OktaProvisioningToggleStatus();

            } else {


            }
        }
        else if (this.DeactivateUsers != null && ec.Excludes("deactivateUsers",true))
        {
            this.DeactivateUsers = null;
        }
        //      C# -> OktaProvisioningPasswordChange? PasswordChange
        // GraphQL -> passwordChange: OktaProvisioningPasswordChange! (enum)
        if (ec.Includes("passwordChange",true))
        {
            if(this.PasswordChange == null) {

                this.PasswordChange = new OktaProvisioningPasswordChange();

            } else {


            }
        }
        else if (this.PasswordChange != null && ec.Excludes("passwordChange",true))
        {
            this.PasswordChange = null;
        }
        //      C# -> OktaProvisioningPasswordSeed? PasswordSeed
        // GraphQL -> passwordSeed: OktaProvisioningPasswordSeed! (enum)
        if (ec.Includes("passwordSeed",true))
        {
            if(this.PasswordSeed == null) {

                this.PasswordSeed = new OktaProvisioningPasswordSeed();

            } else {


            }
        }
        else if (this.PasswordSeed != null && ec.Excludes("passwordSeed",true))
        {
            this.PasswordSeed = null;
        }
        //      C# -> OktaProvisioningToggleStatus? SyncPassword
        // GraphQL -> syncPassword: OktaProvisioningToggleStatus! (enum)
        if (ec.Includes("syncPassword",true))
        {
            if(this.SyncPassword == null) {

                this.SyncPassword = new OktaProvisioningToggleStatus();

            } else {


            }
        }
        else if (this.SyncPassword != null && ec.Excludes("syncPassword",true))
        {
            this.SyncPassword = null;
        }
        //      C# -> OktaProvisioningToggleStatus? UpdateUserAttributes
        // GraphQL -> updateUserAttributes: OktaProvisioningToggleStatus! (enum)
        if (ec.Includes("updateUserAttributes",true))
        {
            if(this.UpdateUserAttributes == null) {

                this.UpdateUserAttributes = new OktaProvisioningToggleStatus();

            } else {


            }
        }
        else if (this.UpdateUserAttributes != null && ec.Excludes("updateUserAttributes",true))
        {
            this.UpdateUserAttributes = null;
        }
    }


    #endregion

    } // class OktaUserProvisioningAttributes
    
    #endregion

    public static class ListOktaUserProvisioningAttributesExtensions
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
            this List<OktaUserProvisioningAttributes> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaUserProvisioningAttributes> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaUserProvisioningAttributes> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaUserProvisioningAttributes());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaUserProvisioningAttributes> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types