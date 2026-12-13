// Mutation.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region Mutation
    public class Mutation
    {
        #region members
        //      C# -> CloudAccount? CreateAwsAccount
        // GraphQL -> createAwsAccount: CloudAccount! (interface)
        public static string CreateAwsAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAwsAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAwsAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<CloudAccount>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (CloudAccount)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create CloudAccount composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateAwsReaderTarget
        // GraphQL -> createAwsReaderTarget: Target! (interface)
        public static string CreateAwsReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAwsReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAwsReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateAwsTarget
        // GraphQL -> createAwsTarget: Target! (interface)
        public static string CreateAwsTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAwsTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAwsTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> CloudAccount? CreateAzureAccount
        // GraphQL -> createAzureAccount: CloudAccount! (interface)
        public static string CreateAzureAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAzureAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAzureAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<CloudAccount>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (CloudAccount)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create CloudAccount composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateAzureReaderTarget
        // GraphQL -> createAzureReaderTarget: Target! (interface)
        public static string CreateAzureReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAzureReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAzureReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateAzureTarget
        // GraphQL -> createAzureTarget: Target! (interface)
        public static string CreateAzureTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAzureTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAzureTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateGcpReaderTarget
        // GraphQL -> createGcpReaderTarget: Target! (interface)
        public static string CreateGcpReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createGcpReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateGcpReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateGcpTarget
        // GraphQL -> createGcpTarget: Target! (interface)
        public static string CreateGcpTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createGcpTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateGcpTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateGlacierReaderTarget
        // GraphQL -> createGlacierReaderTarget: Target! (interface)
        public static string CreateGlacierReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createGlacierReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateGlacierReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateNfsReaderTarget
        // GraphQL -> createNfsReaderTarget: Target! (interface)
        public static string CreateNfsReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createNfsReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateNfsReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateNfsTarget
        // GraphQL -> createNfsTarget: Target! (interface)
        public static string CreateNfsTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createNfsTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateNfsTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateRcsReaderTarget
        // GraphQL -> createRcsReaderTarget: Target! (interface)
        public static string CreateRcsReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRcsReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRcsReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateRcsTarget
        // GraphQL -> createRcsTarget: Target! (interface)
        public static string CreateRcsTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRcsTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRcsTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> List<Target>? CreateRcvAwsLocationsFromTemplate
        // GraphQL -> createRcvAwsLocationsFromTemplate: [Target!]! (interface)
        public static string CreateRcvAwsLocationsFromTemplate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRcvAwsLocationsFromTemplate" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRcvAwsLocationsFromTemplateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<Target>();
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> Target? CreateRcvAwsReaderTarget
        // GraphQL -> createRcvAwsReaderTarget: Target! (interface)
        public static string CreateRcvAwsReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRcvAwsReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRcvAwsReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateRcvGcpReaderTarget
        // GraphQL -> createRcvGcpReaderTarget: Target! (interface)
        public static string CreateRcvGcpReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRcvGcpReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRcvGcpReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> List<Target>? CreateRcvLocationsFromTemplate
        // GraphQL -> createRcvLocationsFromTemplate: [Target!]! (interface)
        public static string CreateRcvLocationsFromTemplate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRcvLocationsFromTemplate" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRcvLocationsFromTemplateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<Target>();
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> Target? CreateS3CompatibleReaderTarget
        // GraphQL -> createS3CompatibleReaderTarget: Target! (interface)
        public static string CreateS3CompatibleReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createS3CompatibleReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateS3CompatibleReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateS3CompatibleTarget
        // GraphQL -> createS3CompatibleTarget: Target! (interface)
        public static string CreateS3CompatibleTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createS3CompatibleTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateS3CompatibleTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateTapeReaderTarget
        // GraphQL -> createTapeReaderTarget: Target! (interface)
        public static string CreateTapeReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createTapeReaderTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateTapeReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? CreateTapeTarget
        // GraphQL -> createTapeTarget: Target! (interface)
        public static string CreateTapeTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createTapeTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateTapeTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> CloudAccount? UpdateAwsAccount
        // GraphQL -> updateAwsAccount: CloudAccount! (interface)
        public static string UpdateAwsAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAwsAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAwsAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<CloudAccount>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (CloudAccount)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create CloudAccount composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateAwsTarget
        // GraphQL -> updateAwsTarget: Target! (interface)
        public static string UpdateAwsTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAwsTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAwsTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> CloudAccount? UpdateAzureAccount
        // GraphQL -> updateAzureAccount: CloudAccount! (interface)
        public static string UpdateAzureAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAzureAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAzureAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<CloudAccount>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (CloudAccount)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create CloudAccount composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateAzureTarget
        // GraphQL -> updateAzureTarget: Target! (interface)
        public static string UpdateAzureTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAzureTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAzureTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateGcpTarget
        // GraphQL -> updateGcpTarget: Target! (interface)
        public static string UpdateGcpTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateGcpTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateGcpTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateGlacierTarget
        // GraphQL -> updateGlacierTarget: Target! (interface)
        public static string UpdateGlacierTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateGlacierTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateGlacierTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateNfsTarget
        // GraphQL -> updateNfsTarget: Target! (interface)
        public static string UpdateNfsTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateNfsTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateNfsTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateRcvAzureChildCnpLocation
        // GraphQL -> updateRcvAzureChildCnpLocation: Target! (interface)
        public static string UpdateRcvAzureChildCnpLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateRcvAzureChildCnpLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateRcvAzureChildCnpLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateRcvTarget
        // GraphQL -> updateRcvTarget: Target! (interface)
        public static string UpdateRcvTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateRcvTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateRcvTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateS3CompatibleTarget
        // GraphQL -> updateS3CompatibleTarget: Target! (interface)
        public static string UpdateS3CompatibleTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateS3CompatibleTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateS3CompatibleTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> Target? UpdateTapeTarget
        // GraphQL -> updateTapeTarget: Target! (interface)
        public static string UpdateTapeTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateTapeTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateTapeTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var list = new List<Target>();
            list.ApplyExploratoryFieldSpec(ec);
            var fieldSpecObj = (Target)InterfaceHelper.MakeCompositeFromList(list);
            if (fieldSpecObj == null) {
                throw new InvalidOperationException("Could not create Target composite object");
            }
            return fieldSpecObj;
        }

        //      C# -> System.String? AddAzureDevOpsCloudAccount
        // GraphQL -> addAzureDevOpsCloudAccount: Void (scalar)
        public static string AddAzureDevOpsCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAzureDevOpsCloudAccount" + args + "\n";
        }
        public static object AddAzureDevOpsCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AddAzureDevOpsCloudAccountWithoutOauth
        // GraphQL -> addAzureDevOpsCloudAccountWithoutOauth: Void (scalar)
        public static string AddAzureDevOpsCloudAccountWithoutOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAzureDevOpsCloudAccountWithoutOauth" + args + "\n";
        }
        public static object AddAzureDevOpsCloudAccountWithoutOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Int64? AddCertificate
        // GraphQL -> addCertificate: Long! (scalar)
        public static string AddCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nname: $name\ndescription: $description\ncsrId: $csrId\nprivateKey: $privateKey\ncertificate: $certificate\n)";
            return "addCertificate" + args + "\n";
        }
        public static object AddCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return new System.Int64() ;
        }

        //      C# -> System.String? AddCloudDirectGenericS3TenantCredentials
        // GraphQL -> addCloudDirectGenericS3TenantCredentials: Void (scalar)
        public static string AddCloudDirectGenericS3TenantCredentials(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addCloudDirectGenericS3TenantCredentials" + args + "\n";
        }
        public static object AddCloudDirectGenericS3TenantCredentialsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AddEmailDomainAllowlistEntries
        // GraphQL -> addEmailDomainAllowlistEntries: Void (scalar)
        public static string AddEmailDomainAllowlistEntries(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addEmailDomainAllowlistEntries" + args + "\n";
        }
        public static object AddEmailDomainAllowlistEntriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AddGitHubCloudAccount
        // GraphQL -> addGitHubCloudAccount: Void (scalar)
        public static string AddGitHubCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addGitHubCloudAccount" + args + "\n";
        }
        public static object AddGitHubCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? AddInventoryWorkloads
        // GraphQL -> addInventoryWorkloads: Boolean! (scalar)
        public static string AddInventoryWorkloads(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addInventoryWorkloads" + args + "\n";
        }
        public static object AddInventoryWorkloadsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? AddIpWhitelistEntries
        // GraphQL -> addIpWhitelistEntries: Void (scalar)
        public static string AddIpWhitelistEntries(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addIpWhitelistEntries" + args + "\n";
        }
        public static object AddIpWhitelistEntriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AddPolicyObjects
        // GraphQL -> addPolicyObjects: String! (scalar)
        public static string AddPolicyObjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\npolicyIds: $policyIds\nobjectIds: $objectIds\nobjectRootIds: $objectRootIds\nclusterIds: $clusterIds\n)";
            return "addPolicyObjects" + args + "\n";
        }
        public static object AddPolicyObjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? AddRoleAssignments
        // GraphQL -> addRoleAssignments: Boolean! (scalar)
        public static string AddRoleAssignments(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nuserIds: $userIds\ngroupIds: $groupIds\nroleIds: $roleIds\n)";
            return "addRoleAssignments" + args + "\n";
        }
        public static object AddRoleAssignmentsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? AirGapStatus
        // GraphQL -> airGapStatus: Void (scalar)
        public static string AirGapStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "airGapStatus" + args + "\n";
        }
        public static object AirGapStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ApproveTprRequest
        // GraphQL -> approveTprRequest: Void (scalar)
        public static string ApproveTprRequest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "approveTprRequest" + args + "\n";
        }
        public static object ApproveTprRequestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ArchiveCrawl
        // GraphQL -> archiveCrawl: String! (scalar)
        public static string ArchiveCrawl(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ncrawlId: $crawlId\n)";
            return "archiveCrawl" + args + "\n";
        }
        public static object ArchiveCrawlFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AssignObjectsToTag
        // GraphQL -> assignObjectsToTag: Void (scalar)
        public static string AssignObjectsToTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignObjectsToTag" + args + "\n";
        }
        public static object AssignObjectsToTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AssignObjectsToTags
        // GraphQL -> assignObjectsToTags: Void (scalar)
        public static string AssignObjectsToTags(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignObjectsToTags" + args + "\n";
        }
        public static object AssignObjectsToTagsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AssignVmName
        // GraphQL -> assignVmName: Void (scalar)
        public static string AssignVmName(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignVmName" + args + "\n";
        }
        public static object AssignVmNameFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AwsTriggerCftStatusPolling
        // GraphQL -> awsTriggerCftStatusPolling: Void (scalar)
        public static string AwsTriggerCftStatusPolling(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "awsTriggerCftStatusPolling" + args + "\n";
        }
        public static object AwsTriggerCftStatusPollingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AzureSetRubrikCustomerAppForAzureDevops
        // GraphQL -> azureSetRubrikCustomerAppForAzureDevops: Void (scalar)
        public static string AzureSetRubrikCustomerAppForAzureDevops(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "azureSetRubrikCustomerAppForAzureDevops" + args + "\n";
        }
        public static object AzureSetRubrikCustomerAppForAzureDevopsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? AzureUpdateTenantForSubscription
        // GraphQL -> azureUpdateTenantForSubscription: Void (scalar)
        public static string AzureUpdateTenantForSubscription(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "azureUpdateTenantForSubscription" + args + "\n";
        }
        public static object AzureUpdateTenantForSubscriptionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? BatchDeassignRoleFromUserGroups
        // GraphQL -> batchDeassignRoleFromUserGroups: Boolean! (scalar)
        public static string BatchDeassignRoleFromUserGroups(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nuserGroupToRoles: $userGroupToRoles\n)";
            return "batchDeassignRoleFromUserGroups" + args + "\n";
        }
        public static object BatchDeassignRoleFromUserGroupsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? BatchQuarantineOperations
        // GraphQL -> batchQuarantineOperations: Void (scalar)
        public static string BatchQuarantineOperations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchQuarantineOperations" + args + "\n";
        }
        public static object BatchQuarantineOperationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? BulkDeleteNasShares
        // GraphQL -> bulkDeleteNasShares: Void (scalar)
        public static string BulkDeleteNasShares(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteNasShares" + args + "\n";
        }
        public static object BulkDeleteNasSharesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? BulkUpdateNasNamespaces
        // GraphQL -> bulkUpdateNasNamespaces: Void (scalar)
        public static string BulkUpdateNasNamespaces(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateNasNamespaces" + args + "\n";
        }
        public static object BulkUpdateNasNamespacesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? BulkUpdatePolicyViolations
        // GraphQL -> bulkUpdatePolicyViolations: Void (scalar)
        public static string BulkUpdatePolicyViolations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdatePolicyViolations" + args + "\n";
        }
        public static object BulkUpdatePolicyViolationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? BulkUpdateRansomwareInvestigationStatus
        // GraphQL -> bulkUpdateRansomwareInvestigationStatus: Void (scalar)
        public static string BulkUpdateRansomwareInvestigationStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateRansomwareInvestigationStatus" + args + "\n";
        }
        public static object BulkUpdateRansomwareInvestigationStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? CancelActivitySeries
        // GraphQL -> cancelActivitySeries: Boolean! (scalar)
        public static string CancelActivitySeries(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cancelActivitySeries" + args + "\n";
        }
        public static object CancelActivitySeriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? CancelThreatHunt
        // GraphQL -> cancelThreatHunt: Void (scalar)
        public static string CancelThreatHunt(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cancelThreatHunt" + args + "\n";
        }
        public static object CancelThreatHuntFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CancelTprRequest
        // GraphQL -> cancelTprRequest: Void (scalar)
        public static string CancelTprRequest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cancelTprRequest" + args + "\n";
        }
        public static object CancelTprRequestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ChangeCurrentUserPassword
        // GraphQL -> changeCurrentUserPassword: Void (scalar)
        public static string ChangeCurrentUserPassword(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "changeCurrentUserPassword" + args + "\n";
        }
        public static object ChangeCurrentUserPasswordFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? ChangePassword
        // GraphQL -> changePassword: Boolean! (scalar)
        public static string ChangePassword(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "changePassword" + args + "\n";
        }
        public static object ChangePasswordFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? CloudDirectDeleteGlobalSmbUser
        // GraphQL -> cloudDirectDeleteGlobalSmbUser: Void (scalar)
        public static string CloudDirectDeleteGlobalSmbUser(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectDeleteGlobalSmbUser" + args + "\n";
        }
        public static object CloudDirectDeleteGlobalSmbUserFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CloudDirectSystemDelete
        // GraphQL -> cloudDirectSystemDelete: Void (scalar)
        public static string CloudDirectSystemDelete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectSystemDelete" + args + "\n";
        }
        public static object CloudDirectSystemDeleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CompleteAzureAdAppUpdate
        // GraphQL -> completeAzureAdAppUpdate: Void (scalar)
        public static string CompleteAzureAdAppUpdate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "completeAzureAdAppUpdate" + args + "\n";
        }
        public static object CompleteAzureAdAppUpdateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CompleteAzureDevOpsOauth
        // GraphQL -> completeAzureDevOpsOauth: Void (scalar)
        public static string CompleteAzureDevOpsOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "completeAzureDevOpsOauth" + args + "\n";
        }
        public static object CompleteAzureDevOpsOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CompleteGitHubAppInstallation
        // GraphQL -> completeGitHubAppInstallation: Void (scalar)
        public static string CompleteGitHubAppInstallation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "completeGitHubAppInstallation" + args + "\n";
        }
        public static object CompleteGitHubAppInstallationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateCrossAccountPair
        // GraphQL -> createCrossAccountPair: Void (scalar)
        public static string CreateCrossAccountPair(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCrossAccountPair" + args + "\n";
        }
        public static object CreateCrossAccountPairFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateDistributionListDigestBatch
        // GraphQL -> createDistributionListDigestBatch: Void (scalar)
        public static string CreateDistributionListDigestBatch(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createDistributionListDigestBatch" + args + "\n";
        }
        public static object CreateDistributionListDigestBatchFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateEventDigestBatch
        // GraphQL -> createEventDigestBatch: Void (scalar)
        public static string CreateEventDigestBatch(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createEventDigestBatch" + args + "\n";
        }
        public static object CreateEventDigestBatchFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateRecoveryScheduleV2
        // GraphQL -> createRecoveryScheduleV2: Void (scalar)
        public static string CreateRecoveryScheduleV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRecoveryScheduleV2" + args + "\n";
        }
        public static object CreateRecoveryScheduleV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateReplicationPair
        // GraphQL -> createReplicationPair: Void (scalar)
        public static string CreateReplicationPair(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createReplicationPair" + args + "\n";
        }
        public static object CreateReplicationPairFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateRole
        // GraphQL -> createRole: UUID! (scalar)
        public static string CreateRole(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nname: $name\ndescription: $description\nisSynced: $isSynced\npermissions: $permissions\n)";
            return "createRole" + args + "\n";
        }
        public static object CreateRoleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateUser
        // GraphQL -> createUser: String! (scalar)
        public static string CreateUser(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nemail: $email\nroleIds: $roleIds\n)";
            return "createUser" + args + "\n";
        }
        public static object CreateUserFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? CreateUserWithPassword
        // GraphQL -> createUserWithPassword: String! (scalar)
        public static string CreateUserWithPassword(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createUserWithPassword" + args + "\n";
        }
        public static object CreateUserWithPasswordFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeactivateCustomAnalyzer
        // GraphQL -> deactivateCustomAnalyzer: String! (scalar)
        public static string DeactivateCustomAnalyzer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nanalyzerId: $analyzerId\ndisableAnalyzer: $disableAnalyzer\n)";
            return "deactivateCustomAnalyzer" + args + "\n";
        }
        public static object DeactivateCustomAnalyzerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeactivateOthersPat
        // GraphQL -> deactivateOthersPat: Void (scalar)
        public static string DeactivateOthersPat(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deactivateOthersPat" + args + "\n";
        }
        public static object DeactivateOthersPatFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeactivateOwnPat
        // GraphQL -> deactivateOwnPat: Void (scalar)
        public static string DeactivateOwnPat(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deactivateOwnPat" + args + "\n";
        }
        public static object DeactivateOwnPatFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> List<System.String>? DeactivatePolicy
        // GraphQL -> deactivatePolicy: [String!]! (scalar)
        public static string DeactivatePolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\npolicyId: $policyId\nrunAsync: $runAsync\ndisableDataCategory: $disableDataCategory\n)";
            return "deactivatePolicy" + args + "\n";
        }
        public static object DeactivatePolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return new List<System.String>() ;
        }

        //      C# -> System.String? DeleteAllOracleDatabaseSnapshots
        // GraphQL -> deleteAllOracleDatabaseSnapshots: Void (scalar)
        public static string DeleteAllOracleDatabaseSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAllOracleDatabaseSnapshots" + args + "\n";
        }
        public static object DeleteAllOracleDatabaseSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteAwsDataCenterKeyBasedCloudAccount
        // GraphQL -> deleteAwsDataCenterKeyBasedCloudAccount: Void (scalar)
        public static string DeleteAwsDataCenterKeyBasedCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAwsDataCenterKeyBasedCloudAccount" + args + "\n";
        }
        public static object DeleteAwsDataCenterKeyBasedCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteAzureDataCenterCloudAccount
        // GraphQL -> deleteAzureDataCenterCloudAccount: Void (scalar)
        public static string DeleteAzureDataCenterCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAzureDataCenterCloudAccount" + args + "\n";
        }
        public static object DeleteAzureDataCenterCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteAzureDevOpsCloudAccount
        // GraphQL -> deleteAzureDevOpsCloudAccount: Void (scalar)
        public static string DeleteAzureDevOpsCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAzureDevOpsCloudAccount" + args + "\n";
        }
        public static object DeleteAzureDevOpsCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteAzureDevOpsCloudAccountWithoutOauth
        // GraphQL -> deleteAzureDevOpsCloudAccountWithoutOauth: Void (scalar)
        public static string DeleteAzureDevOpsCloudAccountWithoutOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAzureDevOpsCloudAccountWithoutOauth" + args + "\n";
        }
        public static object DeleteAzureDevOpsCloudAccountWithoutOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteBrandLogo
        // GraphQL -> deleteBrandLogo: Void (scalar)
        public static string DeleteBrandLogo(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "deleteBrandLogo" + args + "\n";
        }
        public static object DeleteBrandLogoFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCephSetting
        // GraphQL -> deleteCephSetting: Void (scalar)
        public static string DeleteCephSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCephSetting" + args + "\n";
        }
        public static object DeleteCephSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteCertificate
        // GraphQL -> deleteCertificate: Boolean! (scalar)
        public static string DeleteCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ncertificateId: $certificateId\n)";
            return "deleteCertificate" + args + "\n";
        }
        public static object DeleteCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteCloudDirectGenericS3TenantCredential
        // GraphQL -> deleteCloudDirectGenericS3TenantCredential: Void (scalar)
        public static string DeleteCloudDirectGenericS3TenantCredential(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCloudDirectGenericS3TenantCredential" + args + "\n";
        }
        public static object DeleteCloudDirectGenericS3TenantCredentialFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCloudDirectKerberosCredential
        // GraphQL -> deleteCloudDirectKerberosCredential: Void (scalar)
        public static string DeleteCloudDirectKerberosCredential(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCloudDirectKerberosCredential" + args + "\n";
        }
        public static object DeleteCloudDirectKerberosCredentialFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCloudNativeApplication
        // GraphQL -> deleteCloudNativeApplication: Void (scalar)
        public static string DeleteCloudNativeApplication(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCloudNativeApplication" + args + "\n";
        }
        public static object DeleteCloudNativeApplicationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCloudNativeLabelRule
        // GraphQL -> deleteCloudNativeLabelRule: Void (scalar)
        public static string DeleteCloudNativeLabelRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCloudNativeLabelRule" + args + "\n";
        }
        public static object DeleteCloudNativeLabelRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCloudNativeTagRule
        // GraphQL -> deleteCloudNativeTagRule: Void (scalar)
        public static string DeleteCloudNativeTagRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCloudNativeTagRule" + args + "\n";
        }
        public static object DeleteCloudNativeTagRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteCloudWorkloadSnapshot
        // GraphQL -> deleteCloudWorkloadSnapshot: Boolean! (scalar)
        public static string DeleteCloudWorkloadSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCloudWorkloadSnapshot" + args + "\n";
        }
        public static object DeleteCloudWorkloadSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteClusterRoute
        // GraphQL -> deleteClusterRoute: Void (scalar)
        public static string DeleteClusterRoute(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteClusterRoute" + args + "\n";
        }
        public static object DeleteClusterRouteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCrossAccountPair
        // GraphQL -> deleteCrossAccountPair: Void (scalar)
        public static string DeleteCrossAccountPair(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCrossAccountPair" + args + "\n";
        }
        public static object DeleteCrossAccountPairFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCsr
        // GraphQL -> deleteCsr: Void (scalar)
        public static string DeleteCsr(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCsr" + args + "\n";
        }
        public static object DeleteCsrFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteCustomReport
        // GraphQL -> deleteCustomReport: Void (scalar)
        public static string DeleteCustomReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCustomReport" + args + "\n";
        }
        public static object DeleteCustomReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteDistributionListDigestBatch
        // GraphQL -> deleteDistributionListDigestBatch: Void (scalar)
        public static string DeleteDistributionListDigestBatch(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteDistributionListDigestBatch" + args + "\n";
        }
        public static object DeleteDistributionListDigestBatchFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteEventDigest
        // GraphQL -> deleteEventDigest: Void (scalar)
        public static string DeleteEventDigest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteEventDigest" + args + "\n";
        }
        public static object DeleteEventDigestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteGitHubCloudAccount
        // GraphQL -> deleteGitHubCloudAccount: Void (scalar)
        public static string DeleteGitHubCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteGitHubCloudAccount" + args + "\n";
        }
        public static object DeleteGitHubCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteGuestCredentialById
        // GraphQL -> deleteGuestCredentialById: Boolean! (scalar)
        public static string DeleteGuestCredentialById(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteGuestCredentialById" + args + "\n";
        }
        public static object DeleteGuestCredentialByIdFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteIdentityProviderById
        // GraphQL -> deleteIdentityProviderById: Void (scalar)
        public static string DeleteIdentityProviderById(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteIdentityProviderById" + args + "\n";
        }
        public static object DeleteIdentityProviderByIdFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteIntegration
        // GraphQL -> deleteIntegration: Void (scalar)
        public static string DeleteIntegration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteIntegration" + args + "\n";
        }
        public static object DeleteIntegrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteIntegrations
        // GraphQL -> deleteIntegrations: Void (scalar)
        public static string DeleteIntegrations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteIntegrations" + args + "\n";
        }
        public static object DeleteIntegrationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteIntelFeed
        // GraphQL -> deleteIntelFeed: Void (scalar)
        public static string DeleteIntelFeed(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteIntelFeed" + args + "\n";
        }
        public static object DeleteIntelFeedFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteIpWhitelistEntries
        // GraphQL -> deleteIpWhitelistEntries: Void (scalar)
        public static string DeleteIpWhitelistEntries(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteIpWhitelistEntries" + args + "\n";
        }
        public static object DeleteIpWhitelistEntriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteKmsInstance
        // GraphQL -> deleteKmsInstance: Void (scalar)
        public static string DeleteKmsInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteKmsInstance" + args + "\n";
        }
        public static object DeleteKmsInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteLdapPrincipals
        // GraphQL -> deleteLdapPrincipals: Boolean! (scalar)
        public static string DeleteLdapPrincipals(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nprincipalIds: $principalIds\n)";
            return "deleteLdapPrincipals" + args + "\n";
        }
        public static object DeleteLdapPrincipalsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteMvcProfiles
        // GraphQL -> deleteMvcProfiles: Void (scalar)
        public static string DeleteMvcProfiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteMvcProfiles" + args + "\n";
        }
        public static object DeleteMvcProfilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteOktaSnapshot
        // GraphQL -> deleteOktaSnapshot: Void (scalar)
        public static string DeleteOktaSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteOktaSnapshot" + args + "\n";
        }
        public static object DeleteOktaSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteOrg
        // GraphQL -> deleteOrg: Boolean! (scalar)
        public static string DeleteOrg(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteOrg" + args + "\n";
        }
        public static object DeleteOrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteRecoveryScheduleV2
        // GraphQL -> deleteRecoveryScheduleV2: Void (scalar)
        public static string DeleteRecoveryScheduleV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteRecoveryScheduleV2" + args + "\n";
        }
        public static object DeleteRecoveryScheduleV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteReplicationPair
        // GraphQL -> deleteReplicationPair: Void (scalar)
        public static string DeleteReplicationPair(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteReplicationPair" + args + "\n";
        }
        public static object DeleteReplicationPairFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteRole
        // GraphQL -> deleteRole: Boolean! (scalar)
        public static string DeleteRole(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nroleId: $roleId\n)";
            return "deleteRole" + args + "\n";
        }
        public static object DeleteRoleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteRscTag
        // GraphQL -> deleteRscTag: Void (scalar)
        public static string DeleteRscTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteRscTag" + args + "\n";
        }
        public static object DeleteRscTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteScheduledReport
        // GraphQL -> deleteScheduledReport: Void (scalar)
        public static string DeleteScheduledReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteScheduledReport" + args + "\n";
        }
        public static object DeleteScheduledReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteSecurityPolicy
        // GraphQL -> deleteSecurityPolicy: Void (scalar)
        public static string DeleteSecurityPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\npolicyId: $policyId\npolicyType: $policyType\nkeepViolationsOpenArg: $keepViolationsOpenArg\n)";
            return "deleteSecurityPolicy" + args + "\n";
        }
        public static object DeleteSecurityPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteServiceAccountsFromAccount
        // GraphQL -> deleteServiceAccountsFromAccount: Boolean! (scalar)
        public static string DeleteServiceAccountsFromAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteServiceAccountsFromAccount" + args + "\n";
        }
        public static object DeleteServiceAccountsFromAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteSmbDomain
        // GraphQL -> deleteSmbDomain: Void (scalar)
        public static string DeleteSmbDomain(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSmbDomain" + args + "\n";
        }
        public static object DeleteSmbDomainFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteSnapshots
        // GraphQL -> deleteSnapshots: Void (scalar)
        public static string DeleteSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSnapshots" + args + "\n";
        }
        public static object DeleteSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteSnapshotsOfObjects
        // GraphQL -> deleteSnapshotsOfObjects: Void (scalar)
        public static string DeleteSnapshotsOfObjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSnapshotsOfObjects" + args + "\n";
        }
        public static object DeleteSnapshotsOfObjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteSsoGroupsFromAccount
        // GraphQL -> deleteSsoGroupsFromAccount: Boolean! (scalar)
        public static string DeleteSsoGroupsFromAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSsoGroupsFromAccount" + args + "\n";
        }
        public static object DeleteSsoGroupsFromAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteSyslogExportRule
        // GraphQL -> deleteSyslogExportRule: Void (scalar)
        public static string DeleteSyslogExportRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSyslogExportRule" + args + "\n";
        }
        public static object DeleteSyslogExportRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteTarget
        // GraphQL -> deleteTarget: Void (scalar)
        public static string DeleteTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteTarget" + args + "\n";
        }
        public static object DeleteTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteTargetMapping
        // GraphQL -> deleteTargetMapping: Void (scalar)
        public static string DeleteTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteTargetMapping" + args + "\n";
        }
        public static object DeleteTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteTotpConfig
        // GraphQL -> deleteTotpConfig: Boolean! (scalar)
        public static string DeleteTotpConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nuserId: $userId\n)";
            return "deleteTotpConfig" + args + "\n";
        }
        public static object DeleteTotpConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? DeleteTotpConfigs
        // GraphQL -> deleteTotpConfigs: Boolean! (scalar)
        public static string DeleteTotpConfigs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteTotpConfigs" + args + "\n";
        }
        public static object DeleteTotpConfigsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteTprPolicy
        // GraphQL -> deleteTprPolicy: Void (scalar)
        public static string DeleteTprPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteTprPolicy" + args + "\n";
        }
        public static object DeleteTprPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeleteUserDevice
        // GraphQL -> deleteUserDevice: Void (scalar)
        public static string DeleteUserDevice(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteUserDevice" + args + "\n";
        }
        public static object DeleteUserDeviceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? DeleteUsersFromAccount
        // GraphQL -> deleteUsersFromAccount: Boolean! (scalar)
        public static string DeleteUsersFromAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nids: $ids\n)";
            return "deleteUsersFromAccount" + args + "\n";
        }
        public static object DeleteUsersFromAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? DeleteWebhookV2
        // GraphQL -> deleteWebhookV2: Void (scalar)
        public static string DeleteWebhookV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteWebhookV2" + args + "\n";
        }
        public static object DeleteWebhookV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DenyTprRequests
        // GraphQL -> denyTprRequests: Void (scalar)
        public static string DenyTprRequests(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "denyTprRequests" + args + "\n";
        }
        public static object DenyTprRequestsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DeregisterPrivateContainerRegistry
        // GraphQL -> deregisterPrivateContainerRegistry: Void (scalar)
        public static string DeregisterPrivateContainerRegistry(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deregisterPrivateContainerRegistry" + args + "\n";
        }
        public static object DeregisterPrivateContainerRegistryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DisableEmailDomainAllowlist
        // GraphQL -> disableEmailDomainAllowlist: Void (scalar)
        public static string DisableEmailDomainAllowlist(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "disableEmailDomainAllowlist" + args + "\n";
        }
        public static object DisableEmailDomainAllowlistFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DisableSupportUserAccess
        // GraphQL -> disableSupportUserAccess: Void (scalar)
        public static string DisableSupportUserAccess(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "disableSupportUserAccess" + args + "\n";
        }
        public static object DisableSupportUserAccessFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DisableTprOrg
        // GraphQL -> disableTprOrg: Void (scalar)
        public static string DisableTprOrg(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "disableTprOrg" + args + "\n";
        }
        public static object DisableTprOrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DisconnectAwsExocomputeCluster
        // GraphQL -> disconnectAwsExocomputeCluster: Void (scalar)
        public static string DisconnectAwsExocomputeCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "disconnectAwsExocomputeCluster" + args + "\n";
        }
        public static object DisconnectAwsExocomputeClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? DisconnectExocomputeCluster
        // GraphQL -> disconnectExocomputeCluster: Void (scalar)
        public static string DisconnectExocomputeCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "disconnectExocomputeCluster" + args + "\n";
        }
        public static object DisconnectExocomputeClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? EditUserDevice
        // GraphQL -> editUserDevice: Void (scalar)
        public static string EditUserDevice(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "editUserDevice" + args + "\n";
        }
        public static object EditUserDeviceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? EnableEmailDomainAllowlist
        // GraphQL -> enableEmailDomainAllowlist: Void (scalar)
        public static string EnableEmailDomainAllowlist(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "enableEmailDomainAllowlist" + args + "\n";
        }
        public static object EnableEmailDomainAllowlistFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? EnableIntegration
        // GraphQL -> enableIntegration: Void (scalar)
        public static string EnableIntegration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableIntegration" + args + "\n";
        }
        public static object EnableIntegrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? EnableSupportUserAccess
        // GraphQL -> enableSupportUserAccess: Void (scalar)
        public static string EnableSupportUserAccess(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableSupportUserAccess" + args + "\n";
        }
        public static object EnableSupportUserAccessFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? EnableThreatMonitoring
        // GraphQL -> enableThreatMonitoring: Void (scalar)
        public static string EnableThreatMonitoring(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableThreatMonitoring" + args + "\n";
        }
        public static object EnableThreatMonitoringFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? EnableTprOrg
        // GraphQL -> enableTprOrg: Void (scalar)
        public static string EnableTprOrg(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableTprOrg" + args + "\n";
        }
        public static object EnableTprOrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ExcludeAwsNativeEbsVolumesFromSnapshot
        // GraphQL -> excludeAwsNativeEbsVolumesFromSnapshot: Void (scalar)
        public static string ExcludeAwsNativeEbsVolumesFromSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "excludeAwsNativeEbsVolumesFromSnapshot" + args + "\n";
        }
        public static object ExcludeAwsNativeEbsVolumesFromSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ExcludeAzureNativeManagedDisksFromSnapshot
        // GraphQL -> excludeAzureNativeManagedDisksFromSnapshot: Void (scalar)
        public static string ExcludeAzureNativeManagedDisksFromSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "excludeAzureNativeManagedDisksFromSnapshot" + args + "\n";
        }
        public static object ExcludeAzureNativeManagedDisksFromSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ExcludeAzureStorageAccountContainers
        // GraphQL -> excludeAzureStorageAccountContainers: Void (scalar)
        public static string ExcludeAzureStorageAccountContainers(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "excludeAzureStorageAccountContainers" + args + "\n";
        }
        public static object ExcludeAzureStorageAccountContainersFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ExcludeSharepointObjectsFromProtection
        // GraphQL -> excludeSharepointObjectsFromProtection: Void (scalar)
        public static string ExcludeSharepointObjectsFromProtection(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "excludeSharepointObjectsFromProtection" + args + "\n";
        }
        public static object ExcludeSharepointObjectsFromProtectionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ExecuteTprRequests
        // GraphQL -> executeTprRequests: Void (scalar)
        public static string ExecuteTprRequests(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "executeTprRequests" + args + "\n";
        }
        public static object ExecuteTprRequestsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? GcpBulkSetCloudAccountProperties
        // GraphQL -> gcpBulkSetCloudAccountProperties: Boolean! (scalar)
        public static string GcpBulkSetCloudAccountProperties(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpBulkSetCloudAccountProperties" + args + "\n";
        }
        public static object GcpBulkSetCloudAccountPropertiesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? GcpCloudAccountAddManualAuthProject
        // GraphQL -> gcpCloudAccountAddManualAuthProject: Boolean! (scalar)
        public static string GcpCloudAccountAddManualAuthProject(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpCloudAccountAddManualAuthProject" + args + "\n";
        }
        public static object GcpCloudAccountAddManualAuthProjectFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? GcpNativeExcludeDisksFromInstanceSnapshot
        // GraphQL -> gcpNativeExcludeDisksFromInstanceSnapshot: Void (scalar)
        public static string GcpNativeExcludeDisksFromInstanceSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeExcludeDisksFromInstanceSnapshot" + args + "\n";
        }
        public static object GcpNativeExcludeDisksFromInstanceSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? GcpSetDefaultServiceAccountJwtConfig
        // GraphQL -> gcpSetDefaultServiceAccountJwtConfig: Boolean! (scalar)
        public static string GcpSetDefaultServiceAccountJwtConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpSetDefaultServiceAccountJwtConfig" + args + "\n";
        }
        public static object GcpSetDefaultServiceAccountJwtConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? HideRevealNasNamespaces
        // GraphQL -> hideRevealNasNamespaces: Void (scalar)
        public static string HideRevealNasNamespaces(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "hideRevealNasNamespaces" + args + "\n";
        }
        public static object HideRevealNasNamespacesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? InviteSsoGroup
        // GraphQL -> inviteSsoGroup: Boolean! (scalar)
        public static string InviteSsoGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "inviteSsoGroup" + args + "\n";
        }
        public static object InviteSsoGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? JoinSmbDomain
        // GraphQL -> joinSmbDomain: Void (scalar)
        public static string JoinSmbDomain(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "joinSmbDomain" + args + "\n";
        }
        public static object JoinSmbDomainFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? LockCyberRecovery
        // GraphQL -> lockCyberRecovery: Void (scalar)
        public static string LockCyberRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "lockCyberRecovery" + args + "\n";
        }
        public static object LockCyberRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? LockUsersByAdmin
        // GraphQL -> lockUsersByAdmin: Void (scalar)
        public static string LockUsersByAdmin(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "lockUsersByAdmin" + args + "\n";
        }
        public static object LockUsersByAdminFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ModifyActiveDirectoryLiveMount
        // GraphQL -> modifyActiveDirectoryLiveMount: Void (scalar)
        public static string ModifyActiveDirectoryLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "modifyActiveDirectoryLiveMount" + args + "\n";
        }
        public static object ModifyActiveDirectoryLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ModifyDistributionListDigestBatch
        // GraphQL -> modifyDistributionListDigestBatch: Void (scalar)
        public static string ModifyDistributionListDigestBatch(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "modifyDistributionListDigestBatch" + args + "\n";
        }
        public static object ModifyDistributionListDigestBatchFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ModifyEventDigestBatch
        // GraphQL -> modifyEventDigestBatch: Void (scalar)
        public static string ModifyEventDigestBatch(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "modifyEventDigestBatch" + args + "\n";
        }
        public static object ModifyEventDigestBatchFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ModifyIdentityProvider
        // GraphQL -> modifyIdentityProvider: Void (scalar)
        public static string ModifyIdentityProvider(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "modifyIdentityProvider" + args + "\n";
        }
        public static object ModifyIdentityProviderFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? MutateRole
        // GraphQL -> mutateRole: UUID! (scalar)
        public static string MutateRole(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nroleId: $roleId\nname: $name\ndescription: $description\npermissions: $permissions\nprotectableClusters: $protectableClusters\nisSynced: $isSynced\ntagPermissions: $tagPermissions\n)";
            return "mutateRole" + args + "\n";
        }
        public static object MutateRoleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? PatchAwsAuthenticationServerBasedCloudAccount
        // GraphQL -> patchAwsAuthenticationServerBasedCloudAccount: Boolean! (scalar)
        public static string PatchAwsAuthenticationServerBasedCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchAwsAuthenticationServerBasedCloudAccount" + args + "\n";
        }
        public static object PatchAwsAuthenticationServerBasedCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? PatchAwsIamUserBasedCloudAccount
        // GraphQL -> patchAwsIamUserBasedCloudAccount: Boolean! (scalar)
        public static string PatchAwsIamUserBasedCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchAwsIamUserBasedCloudAccount" + args + "\n";
        }
        public static object PatchAwsIamUserBasedCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? PatchFusionComputeVm
        // GraphQL -> patchFusionComputeVm: Void (scalar)
        public static string PatchFusionComputeVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchFusionComputeVm" + args + "\n";
        }
        public static object PatchFusionComputeVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? PauseClusterAlerts
        // GraphQL -> pauseClusterAlerts: Void (scalar)
        public static string PauseClusterAlerts(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "pauseClusterAlerts" + args + "\n";
        }
        public static object PauseClusterAlertsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? PreprocessArchivalEnablement
        // GraphQL -> preprocessArchivalEnablement: Void (scalar)
        public static string PreprocessArchivalEnablement(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "preprocessArchivalEnablement" + args + "\n";
        }
        public static object PreprocessArchivalEnablementFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? PromoteReaderTarget
        // GraphQL -> promoteReaderTarget: Void (scalar)
        public static string PromoteReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "promoteReaderTarget" + args + "\n";
        }
        public static object PromoteReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? RefreshReaderTarget
        // GraphQL -> refreshReaderTarget: Void (scalar)
        public static string RefreshReaderTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshReaderTarget" + args + "\n";
        }
        public static object RefreshReaderTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? RegisterProductInterest
        // GraphQL -> registerProductInterest: Void (scalar)
        public static string RegisterProductInterest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerProductInterest" + args + "\n";
        }
        public static object RegisterProductInterestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ReleasePersistentExoclusters
        // GraphQL -> releasePersistentExoclusters: Void (scalar)
        public static string ReleasePersistentExoclusters(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "releasePersistentExoclusters" + args + "\n";
        }
        public static object ReleasePersistentExoclustersFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? RemoveCdmCluster
        // GraphQL -> removeCdmCluster: Boolean! (scalar)
        public static string RemoveCdmCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nclusterUUID: $clusterUUID\nisForce: $isForce\nexpireInDays: $expireInDays\nshouldDeleteRcvLocations: $shouldDeleteRcvLocations\n)";
            return "removeCdmCluster" + args + "\n";
        }
        public static object RemoveCdmClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? RemoveEmailDomainAllowlistEntries
        // GraphQL -> removeEmailDomainAllowlistEntries: Void (scalar)
        public static string RemoveEmailDomainAllowlistEntries(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeEmailDomainAllowlistEntries" + args + "\n";
        }
        public static object RemoveEmailDomainAllowlistEntriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? RemoveInventoryWorkloads
        // GraphQL -> removeInventoryWorkloads: Boolean! (scalar)
        public static string RemoveInventoryWorkloads(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeInventoryWorkloads" + args + "\n";
        }
        public static object RemoveInventoryWorkloadsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? RemoveLdapIntegration
        // GraphQL -> removeLdapIntegration: Boolean! (scalar)
        public static string RemoveLdapIntegration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nid: $id\n)";
            return "removeLdapIntegration" + args + "\n";
        }
        public static object RemoveLdapIntegrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> List<System.String>? RemovePolicyObjects
        // GraphQL -> removePolicyObjects: [String!]! (scalar)
        public static string RemovePolicyObjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\npolicyIds: $policyIds\nobjectIds: $objectIds\nobjectRootIds: $objectRootIds\nclusterIds: $clusterIds\nrunAsync: $runAsync\n)";
            return "removePolicyObjects" + args + "\n";
        }
        public static object RemovePolicyObjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return new List<System.String>() ;
        }

        //      C# -> System.String? RemovePrivateEndpointConnection
        // GraphQL -> removePrivateEndpointConnection: Void (scalar)
        public static string RemovePrivateEndpointConnection(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removePrivateEndpointConnection" + args + "\n";
        }
        public static object RemovePrivateEndpointConnectionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ResetAllOrgUsersPasswords
        // GraphQL -> resetAllOrgUsersPasswords: Void (scalar)
        public static string ResetAllOrgUsersPasswords(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "resetAllOrgUsersPasswords" + args + "\n";
        }
        public static object ResetAllOrgUsersPasswordsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ResetUsersPasswordsWithUserIds
        // GraphQL -> resetUsersPasswordsWithUserIds: Void (scalar)
        public static string ResetUsersPasswordsWithUserIds(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resetUsersPasswordsWithUserIds" + args + "\n";
        }
        public static object ResetUsersPasswordsWithUserIdsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ResolveAnomaly
        // GraphQL -> resolveAnomaly: Void (scalar)
        public static string ResolveAnomaly(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resolveAnomaly" + args + "\n";
        }
        public static object ResolveAnomalyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ResumeRecovery
        // GraphQL -> resumeRecovery: Void (scalar)
        public static string ResumeRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resumeRecovery" + args + "\n";
        }
        public static object ResumeRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? RevokeAllOrgRoles
        // GraphQL -> revokeAllOrgRoles: Void (scalar)
        public static string RevokeAllOrgRoles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "revokeAllOrgRoles" + args + "\n";
        }
        public static object RevokeAllOrgRolesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? ScheduleBulkCertRotation
        // GraphQL -> scheduleBulkCertRotation: Void (scalar)
        public static string ScheduleBulkCertRotation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "scheduleBulkCertRotation" + args + "\n";
        }
        public static object ScheduleBulkCertRotationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetAdForestTransitionAccountSetting
        // GraphQL -> setAdForestTransitionAccountSetting: Void (scalar)
        public static string SetAdForestTransitionAccountSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nastValue: $astValue\n)";
            return "setAdForestTransitionAccountSetting" + args + "\n";
        }
        public static object SetAdForestTransitionAccountSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? SetAzureCloudAccountCustomerAppCredentials
        // GraphQL -> setAzureCloudAccountCustomerAppCredentials: Boolean! (scalar)
        public static string SetAzureCloudAccountCustomerAppCredentials(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setAzureCloudAccountCustomerAppCredentials" + args + "\n";
        }
        public static object SetAzureCloudAccountCustomerAppCredentialsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? SetBundleApprovalStatus
        // GraphQL -> setBundleApprovalStatus: Void (scalar)
        public static string SetBundleApprovalStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setBundleApprovalStatus" + args + "\n";
        }
        public static object SetBundleApprovalStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetCloudDirectNamespaceOverride
        // GraphQL -> setCloudDirectNamespaceOverride: Void (scalar)
        public static string SetCloudDirectNamespaceOverride(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCloudDirectNamespaceOverride" + args + "\n";
        }
        public static object SetCloudDirectNamespaceOverrideFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetCloudDirectShareExclusions
        // GraphQL -> setCloudDirectShareExclusions: Void (scalar)
        public static string SetCloudDirectShareExclusions(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCloudDirectShareExclusions" + args + "\n";
        }
        public static object SetCloudDirectShareExclusionsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetCloudDirectSystemOverride
        // GraphQL -> setCloudDirectSystemOverride: Void (scalar)
        public static string SetCloudDirectSystemOverride(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCloudDirectSystemOverride" + args + "\n";
        }
        public static object SetCloudDirectSystemOverrideFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetCloudNativeGatewayKmsKeys
        // GraphQL -> setCloudNativeGatewayKmsKeys: Void (scalar)
        public static string SetCloudNativeGatewayKmsKeys(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCloudNativeGatewayKmsKeys" + args + "\n";
        }
        public static object SetCloudNativeGatewayKmsKeysFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetCustomerTags
        // GraphQL -> setCustomerTags: Void (scalar)
        public static string SetCustomerTags(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCustomerTags" + args + "\n";
        }
        public static object SetCustomerTagsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? SetFederatedLoginStatus
        // GraphQL -> setFederatedLoginStatus: Boolean! (scalar)
        public static string SetFederatedLoginStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nfederatedLoginStatusArg: $federatedLoginStatusArg\n)";
            return "setFederatedLoginStatus" + args + "\n";
        }
        public static object SetFederatedLoginStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? SetGcpExocomputeConfigs
        // GraphQL -> setGcpExocomputeConfigs: Void (scalar)
        public static string SetGcpExocomputeConfigs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setGcpExocomputeConfigs" + args + "\n";
        }
        public static object SetGcpExocomputeConfigsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? SetIpWhitelistEnabled
        // GraphQL -> setIpWhitelistEnabled: Boolean! (scalar)
        public static string SetIpWhitelistEnabled(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nenabled: $enabled\n)";
            return "setIpWhitelistEnabled" + args + "\n";
        }
        public static object SetIpWhitelistEnabledFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? SetIpWhitelistSetting
        // GraphQL -> setIpWhitelistSetting: Void (scalar)
        public static string SetIpWhitelistSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setIpWhitelistSetting" + args + "\n";
        }
        public static object SetIpWhitelistSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetIsIdentitySecurityRoleAssignmentComplete
        // GraphQL -> setIsIdentitySecurityRoleAssignmentComplete: Void (scalar)
        public static string SetIsIdentitySecurityRoleAssignmentComplete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nirRoomConfigured: $irRoomConfigured\n)";
            return "setIsIdentitySecurityRoleAssignmentComplete" + args + "\n";
        }
        public static object SetIsIdentitySecurityRoleAssignmentCompleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? SetLdapMfaSetting
        // GraphQL -> setLdapMfaSetting: Boolean! (scalar)
        public static string SetLdapMfaSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setLdapMfaSetting" + args + "\n";
        }
        public static object SetLdapMfaSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? SetMfaSetting
        // GraphQL -> setMfaSetting: Boolean! (scalar)
        public static string SetMfaSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setMfaSetting" + args + "\n";
        }
        public static object SetMfaSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? SetObjectBackupWindows
        // GraphQL -> setObjectBackupWindows: Void (scalar)
        public static string SetObjectBackupWindows(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setObjectBackupWindows" + args + "\n";
        }
        public static object SetObjectBackupWindowsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetObjectsTagsAssignment
        // GraphQL -> setObjectsTagsAssignment: Void (scalar)
        public static string SetObjectsTagsAssignment(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setObjectsTagsAssignment" + args + "\n";
        }
        public static object SetObjectsTagsAssignmentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetPasswordComplexityPolicy
        // GraphQL -> setPasswordComplexityPolicy: Void (scalar)
        public static string SetPasswordComplexityPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setPasswordComplexityPolicy" + args + "\n";
        }
        public static object SetPasswordComplexityPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetPrivateContainerRegistry
        // GraphQL -> setPrivateContainerRegistry: Void (scalar)
        public static string SetPrivateContainerRegistry(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setPrivateContainerRegistry" + args + "\n";
        }
        public static object SetPrivateContainerRegistryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetSsoCertificate
        // GraphQL -> setSsoCertificate: Void (scalar)
        public static string SetSsoCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setSsoCertificate" + args + "\n";
        }
        public static object SetSsoCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SetTempServiceProvider
        // GraphQL -> setTempServiceProvider: Void (scalar)
        public static string SetTempServiceProvider(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setTempServiceProvider" + args + "\n";
        }
        public static object SetTempServiceProviderFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? SetTotpConfig
        // GraphQL -> setTotpConfig: Boolean! (scalar)
        public static string SetTotpConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setTotpConfig" + args + "\n";
        }
        public static object SetTotpConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? SetUserLevelTotpEnforcement
        // GraphQL -> setUserLevelTotpEnforcement: Boolean! (scalar)
        public static string SetUserLevelTotpEnforcement(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setUserLevelTotpEnforcement" + args + "\n";
        }
        public static object SetUserLevelTotpEnforcementFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? SetupCdmTotp
        // GraphQL -> setupCdmTotp: Void (scalar)
        public static string SetupCdmTotp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setupCdmTotp" + args + "\n";
        }
        public static object SetupCdmTotpFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? StartFetchCdmRbacConfigJob
        // GraphQL -> startFetchCdmRbacConfigJob: Void (scalar)
        public static string StartFetchCdmRbacConfigJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startFetchCdmRbacConfigJob" + args + "\n";
        }
        public static object StartFetchCdmRbacConfigJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? StartMigrateCdmRbacConfigJob
        // GraphQL -> startMigrateCdmRbacConfigJob: Void (scalar)
        public static string StartMigrateCdmRbacConfigJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startMigrateCdmRbacConfigJob" + args + "\n";
        }
        public static object StartMigrateCdmRbacConfigJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? StopJobInstanceFromEventSeries
        // GraphQL -> stopJobInstanceFromEventSeries: Void (scalar)
        public static string StopJobInstanceFromEventSeries(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "stopJobInstanceFromEventSeries" + args + "\n";
        }
        public static object StopJobInstanceFromEventSeriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SubmitTprRequest
        // GraphQL -> submitTprRequest: Void (scalar)
        public static string SubmitTprRequest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "submitTprRequest" + args + "\n";
        }
        public static object SubmitTprRequestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SwitchProductToOnboardingMode
        // GraphQL -> switchProductToOnboardingMode: Void (scalar)
        public static string SwitchProductToOnboardingMode(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "switchProductToOnboardingMode" + args + "\n";
        }
        public static object SwitchProductToOnboardingModeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? SyncRotateClusterEncryptionKey
        // GraphQL -> syncRotateClusterEncryptionKey: String! (scalar)
        public static string SyncRotateClusterEncryptionKey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "syncRotateClusterEncryptionKey" + args + "\n";
        }
        public static object SyncRotateClusterEncryptionKeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? TriggerRcvGrsCustomFailover
        // GraphQL -> triggerRcvGrsCustomFailover: Void (scalar)
        public static string TriggerRcvGrsCustomFailover(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "triggerRcvGrsCustomFailover" + args + "\n";
        }
        public static object TriggerRcvGrsCustomFailoverFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UnassignObjectsFromTag
        // GraphQL -> unassignObjectsFromTag: Void (scalar)
        public static string UnassignObjectsFromTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unassignObjectsFromTag" + args + "\n";
        }
        public static object UnassignObjectsFromTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UninstallGitHubApp
        // GraphQL -> uninstallGitHubApp: Void (scalar)
        public static string UninstallGitHubApp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "uninstallGitHubApp" + args + "\n";
        }
        public static object UninstallGitHubAppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UnlockUsersByAdmin
        // GraphQL -> unlockUsersByAdmin: Void (scalar)
        public static string UnlockUsersByAdmin(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unlockUsersByAdmin" + args + "\n";
        }
        public static object UnlockUsersByAdminFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UnmapAzurePersistentStorageSubscription
        // GraphQL -> unmapAzurePersistentStorageSubscription: Void (scalar)
        public static string UnmapAzurePersistentStorageSubscription(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unmapAzurePersistentStorageSubscription" + args + "\n";
        }
        public static object UnmapAzurePersistentStorageSubscriptionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UnmountDisk
        // GraphQL -> unmountDisk: Void (scalar)
        public static string UnmountDisk(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unmountDisk" + args + "\n";
        }
        public static object UnmountDiskFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UnpauseClusterAlerts
        // GraphQL -> unpauseClusterAlerts: Void (scalar)
        public static string UnpauseClusterAlerts(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unpauseClusterAlerts" + args + "\n";
        }
        public static object UnpauseClusterAlertsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? UpdateAccountOwner
        // GraphQL -> updateAccountOwner: Boolean! (scalar)
        public static string UpdateAccountOwner(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nuserId: $userId\n)";
            return "updateAccountOwner" + args + "\n";
        }
        public static object UpdateAccountOwnerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? UpdateAdGroup
        // GraphQL -> updateAdGroup: Void (scalar)
        public static string UpdateAdGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAdGroup" + args + "\n";
        }
        public static object UpdateAdGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateAuthDomainUsersHiddenStatus
        // GraphQL -> updateAuthDomainUsersHiddenStatus: Void (scalar)
        public static string UpdateAuthDomainUsersHiddenStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAuthDomainUsersHiddenStatus" + args + "\n";
        }
        public static object UpdateAuthDomainUsersHiddenStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateAwsCloudAccount
        // GraphQL -> updateAwsCloudAccount: Void (scalar)
        public static string UpdateAwsCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAwsCloudAccount" + args + "\n";
        }
        public static object UpdateAwsCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateAwsIamPair
        // GraphQL -> updateAwsIamPair: Void (scalar)
        public static string UpdateAwsIamPair(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAwsIamPair" + args + "\n";
        }
        public static object UpdateAwsIamPairFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateAwsKms
        // GraphQL -> updateAwsKms: Void (scalar)
        public static string UpdateAwsKms(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAwsKms" + args + "\n";
        }
        public static object UpdateAwsKmsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateAzureDevOpsCloudAccount
        // GraphQL -> updateAzureDevOpsCloudAccount: Void (scalar)
        public static string UpdateAzureDevOpsCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAzureDevOpsCloudAccount" + args + "\n";
        }
        public static object UpdateAzureDevOpsCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateAzureKeyVaultKms
        // GraphQL -> updateAzureKeyVaultKms: Void (scalar)
        public static string UpdateAzureKeyVaultKms(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAzureKeyVaultKms" + args + "\n";
        }
        public static object UpdateAzureKeyVaultKmsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateBackupTriggerForWorkloads
        // GraphQL -> updateBackupTriggerForWorkloads: Void (scalar)
        public static string UpdateBackupTriggerForWorkloads(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateBackupTriggerForWorkloads" + args + "\n";
        }
        public static object UpdateBackupTriggerForWorkloadsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? UpdateCertificate
        // GraphQL -> updateCertificate: Boolean! (scalar)
        public static string UpdateCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ncertificateId: $certificateId\nname: $name\ndescription: $description\ncertificate: $certificate\n)";
            return "updateCertificate" + args + "\n";
        }
        public static object UpdateCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? UpdateCertificateAuthoritySettings
        // GraphQL -> updateCertificateAuthoritySettings: Void (scalar)
        public static string UpdateCertificateAuthoritySettings(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCertificateAuthoritySettings" + args + "\n";
        }
        public static object UpdateCertificateAuthoritySettingsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateCertificateUsagesForCloudAccount
        // GraphQL -> updateCertificateUsagesForCloudAccount: Void (scalar)
        public static string UpdateCertificateUsagesForCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCertificateUsagesForCloudAccount" + args + "\n";
        }
        public static object UpdateCertificateUsagesForCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateCloudNativeLabelRule
        // GraphQL -> updateCloudNativeLabelRule: Void (scalar)
        public static string UpdateCloudNativeLabelRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeLabelRule" + args + "\n";
        }
        public static object UpdateCloudNativeLabelRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateCloudNativeRootThreatMonitoringEnablement
        // GraphQL -> updateCloudNativeRootThreatMonitoringEnablement: Void (scalar)
        public static string UpdateCloudNativeRootThreatMonitoringEnablement(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeRootThreatMonitoringEnablement" + args + "\n";
        }
        public static object UpdateCloudNativeRootThreatMonitoringEnablementFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateCloudNativeTagRule
        // GraphQL -> updateCloudNativeTagRule: Void (scalar)
        public static string UpdateCloudNativeTagRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeTagRule" + args + "\n";
        }
        public static object UpdateCloudNativeTagRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateConfiguredGroup
        // GraphQL -> updateConfiguredGroup: Void (scalar)
        public static string UpdateConfiguredGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateConfiguredGroup" + args + "\n";
        }
        public static object UpdateConfiguredGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateCustomIntelFeed
        // GraphQL -> updateCustomIntelFeed: Void (scalar)
        public static string UpdateCustomIntelFeed(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCustomIntelFeed" + args + "\n";
        }
        public static object UpdateCustomIntelFeedFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateCustomerAppPermissionForAzureSql
        // GraphQL -> updateCustomerAppPermissionForAzureSql: Void (scalar)
        public static string UpdateCustomerAppPermissionForAzureSql(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "updateCustomerAppPermissionForAzureSql" + args + "\n";
        }
        public static object UpdateCustomerAppPermissionForAzureSqlFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateEmailDomainAllowlistEntry
        // GraphQL -> updateEmailDomainAllowlistEntry: Void (scalar)
        public static string UpdateEmailDomainAllowlistEntry(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateEmailDomainAllowlistEntry" + args + "\n";
        }
        public static object UpdateEmailDomainAllowlistEntryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateFeed
        // GraphQL -> updateFeed: Void (scalar)
        public static string UpdateFeed(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFeed" + args + "\n";
        }
        public static object UpdateFeedFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateFusionComputeUnmountTime
        // GraphQL -> updateFusionComputeUnmountTime: Void (scalar)
        public static string UpdateFusionComputeUnmountTime(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFusionComputeUnmountTime" + args + "\n";
        }
        public static object UpdateFusionComputeUnmountTimeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateGitHubCloudAccount
        // GraphQL -> updateGitHubCloudAccount: Void (scalar)
        public static string UpdateGitHubCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateGitHubCloudAccount" + args + "\n";
        }
        public static object UpdateGitHubCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateIntegration
        // GraphQL -> updateIntegration: Void (scalar)
        public static string UpdateIntegration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateIntegration" + args + "\n";
        }
        public static object UpdateIntegrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateIntegrations
        // GraphQL -> updateIntegrations: Void (scalar)
        public static string UpdateIntegrations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateIntegrations" + args + "\n";
        }
        public static object UpdateIntegrationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateIocStatus
        // GraphQL -> updateIocStatus: Void (scalar)
        public static string UpdateIocStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateIocStatus" + args + "\n";
        }
        public static object UpdateIocStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? UpdateIpWhitelist
        // GraphQL -> updateIpWhitelist: Boolean! (scalar)
        public static string UpdateIpWhitelist(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nwhitelistMode: $whitelistMode\nipCidrs: $ipCidrs\n)";
            return "updateIpWhitelist" + args + "\n";
        }
        public static object UpdateIpWhitelistFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? UpdateIpWhitelistEntry
        // GraphQL -> updateIpWhitelistEntry: Void (scalar)
        public static string UpdateIpWhitelistEntry(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateIpWhitelistEntry" + args + "\n";
        }
        public static object UpdateIpWhitelistEntryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateLdapIntegration
        // GraphQL -> updateLdapIntegration: String! (scalar)
        public static string UpdateLdapIntegration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nid: $id\nname: $name\nbindUserName: $bindUserName\nbindUserPassword: $bindUserPassword\nbaseDn: $baseDn\ntrustedCerts: $trustedCerts\ndynamicDnsName: $dynamicDnsName\nldapServers: $ldapServers\nuserSearchFilter: $userSearchFilter\nuserNameAttr: $userNameAttr\ngroupMembershipAttr: $groupMembershipAttr\ngroupSearchFilter: $groupSearchFilter\ngroupMemberAttr: $groupMemberAttr\n)";
            return "updateLdapIntegration" + args + "\n";
        }
        public static object UpdateLdapIntegrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateNasShares
        // GraphQL -> updateNasShares: Void (scalar)
        public static string UpdateNasShares(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateNasShares" + args + "\n";
        }
        public static object UpdateNasSharesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateO365AppPermissions
        // GraphQL -> updateO365AppPermissions: Void (scalar)
        public static string UpdateO365AppPermissions(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateO365AppPermissions" + args + "\n";
        }
        public static object UpdateO365AppPermissionsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateOrgSecurityPolicy
        // GraphQL -> updateOrgSecurityPolicy: Void (scalar)
        public static string UpdateOrgSecurityPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateOrgSecurityPolicy" + args + "\n";
        }
        public static object UpdateOrgSecurityPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdatePatConfigurations
        // GraphQL -> updatePatConfigurations: Void (scalar)
        public static string UpdatePatConfigurations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updatePatConfigurations" + args + "\n";
        }
        public static object UpdatePatConfigurationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdatePolarisReport
        // GraphQL -> updatePolarisReport: Void (scalar)
        public static string UpdatePolarisReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updatePolarisReport" + args + "\n";
        }
        public static object UpdatePolarisReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateReaderLocationMasterKeyWithAzureKeyVaultKey
        // GraphQL -> updateReaderLocationMasterKeyWithAzureKeyVaultKey: Void (scalar)
        public static string UpdateReaderLocationMasterKeyWithAzureKeyVaultKey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateReaderLocationMasterKeyWithAzureKeyVaultKey" + args + "\n";
        }
        public static object UpdateReaderLocationMasterKeyWithAzureKeyVaultKeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateReaderLocationMasterKeyWithOwnerLocationKey
        // GraphQL -> updateReaderLocationMasterKeyWithOwnerLocationKey: Void (scalar)
        public static string UpdateReaderLocationMasterKeyWithOwnerLocationKey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateReaderLocationMasterKeyWithOwnerLocationKey" + args + "\n";
        }
        public static object UpdateReaderLocationMasterKeyWithOwnerLocationKeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateRecoveryScheduleV2
        // GraphQL -> updateRecoveryScheduleV2: Void (scalar)
        public static string UpdateRecoveryScheduleV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateRecoveryScheduleV2" + args + "\n";
        }
        public static object UpdateRecoveryScheduleV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateReplicationTarget
        // GraphQL -> updateReplicationTarget: Void (scalar)
        public static string UpdateReplicationTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateReplicationTarget" + args + "\n";
        }
        public static object UpdateReplicationTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? UpdateRole
        // GraphQL -> updateRole: Boolean! (scalar)
        public static string UpdateRole(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nroleId: $roleId\nname: $name\ndescription: $description\nisSynced: $isSynced\npermissions: $permissions\n)";
            return "updateRole" + args + "\n";
        }
        public static object UpdateRoleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? UpdateRoleAssignments
        // GraphQL -> updateRoleAssignments: Boolean! (scalar)
        public static string UpdateRoleAssignments(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nuserIds: $userIds\ngroupIds: $groupIds\nroleIds: $roleIds\n)";
            return "updateRoleAssignments" + args + "\n";
        }
        public static object UpdateRoleAssignmentsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? UpdateRscTag
        // GraphQL -> updateRscTag: Void (scalar)
        public static string UpdateRscTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateRscTag" + args + "\n";
        }
        public static object UpdateRscTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateSecurityPolicy
        // GraphQL -> updateSecurityPolicy: Void (scalar)
        public static string UpdateSecurityPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateSecurityPolicy" + args + "\n";
        }
        public static object UpdateSecurityPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateSupportUserAccess
        // GraphQL -> updateSupportUserAccess: Void (scalar)
        public static string UpdateSupportUserAccess(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateSupportUserAccess" + args + "\n";
        }
        public static object UpdateSupportUserAccessFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateTprConfiguration
        // GraphQL -> updateTprConfiguration: Void (scalar)
        public static string UpdateTprConfiguration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateTprConfiguration" + args + "\n";
        }
        public static object UpdateTprConfigurationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateTprPolicy
        // GraphQL -> updateTprPolicy: Void (scalar)
        public static string UpdateTprPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateTprPolicy" + args + "\n";
        }
        public static object UpdateTprPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateVlan
        // GraphQL -> updateVlan: Void (scalar)
        public static string UpdateVlan(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVlan" + args + "\n";
        }
        public static object UpdateVlanFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpdateWhitelistedAnalyzers
        // GraphQL -> updateWhitelistedAnalyzers: String! (scalar)
        public static string UpdateWhitelistedAnalyzers(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nstdPath: $stdPath\nsnappableFid: $snappableFid\nsnapshotFid: $snapshotFid\nanalyzerIds: $analyzerIds\nrunAsync: $runAsync\n)";
            return "updateWhitelistedAnalyzers" + args + "\n";
        }
        public static object UpdateWhitelistedAnalyzersFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? UpgradeAwsCloudAccountFeaturesWithoutCft
        // GraphQL -> upgradeAwsCloudAccountFeaturesWithoutCft: Boolean! (scalar)
        public static string UpgradeAwsCloudAccountFeaturesWithoutCft(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeAwsCloudAccountFeaturesWithoutCft" + args + "\n";
        }
        public static object UpgradeAwsCloudAccountFeaturesWithoutCftFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.Boolean? UpgradeAwsIamUserBasedCloudAccountPermissions
        // GraphQL -> upgradeAwsIamUserBasedCloudAccountPermissions: Boolean! (scalar)
        public static string UpgradeAwsIamUserBasedCloudAccountPermissions(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeAwsIamUserBasedCloudAccountPermissions" + args + "\n";
        }
        public static object UpgradeAwsIamUserBasedCloudAccountPermissionsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> System.String? UpgradeCdmManagedTarget
        // GraphQL -> upgradeCdmManagedTarget: Void (scalar)
        public static string UpgradeCdmManagedTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeCdmManagedTarget" + args + "\n";
        }
        public static object UpgradeCdmManagedTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? UpgradeToRsc
        // GraphQL -> upgradeToRsc: Void (scalar)
        public static string UpgradeToRsc(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "upgradeToRsc" + args + "\n";
        }
        public static object UpgradeToRscFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? VsphereVmDeleteSnapshot
        // GraphQL -> vsphereVmDeleteSnapshot: Void (scalar)
        public static string VsphereVmDeleteSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmDeleteSnapshot" + args + "\n";
        }
        public static object VsphereVmDeleteSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? VsphereVmRefreshAgent
        // GraphQL -> vsphereVmRefreshAgent: Void (scalar)
        public static string VsphereVmRefreshAgent(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmRefreshAgent" + args + "\n";
        }
        public static object VsphereVmRefreshAgentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? VsphereVmUnregisterAgent
        // GraphQL -> vsphereVmUnregisterAgent: Void (scalar)
        public static string VsphereVmUnregisterAgent(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmUnregisterAgent" + args + "\n";
        }
        public static object VsphereVmUnregisterAgentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? VsphereVmUpdateAgentCertificate
        // GraphQL -> vsphereVmUpdateAgentCertificate: Void (scalar)
        public static string VsphereVmUpdateAgentCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmUpdateAgentCertificate" + args + "\n";
        }
        public static object VsphereVmUpdateAgentCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.String? VsphereVmUpdateUnmountTime
        // GraphQL -> vsphereVmUpdateUnmountTime: Void (scalar)
        public static string VsphereVmUpdateUnmountTime(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmUpdateUnmountTime" + args + "\n";
        }
        public static object VsphereVmUpdateUnmountTimeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return "FETCH" ;
        }

        //      C# -> System.Boolean? WarmSearchCache
        // GraphQL -> warmSearchCache: Boolean! (scalar)
        public static string WarmSearchCache(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "warmSearchCache" + args + "\n";
        }
        public static object WarmSearchCacheFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            // there is no field spec for scalar types, but we still
            // populate the fieldSpec so that caller can see the type 
            return true ;
        }

        //      C# -> AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksReply? AcknowledgeActiveDirectoryForestRestoreFailedHealthChecks
        // GraphQL -> acknowledgeActiveDirectoryForestRestoreFailedHealthChecks: AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksReply! (type)
        public static string AcknowledgeActiveDirectoryForestRestoreFailedHealthChecks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "acknowledgeActiveDirectoryForestRestoreFailedHealthChecks" + args + "\n{\n" + fs + "}\n";
        }
        public static object AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AcknowledgeActiveDirectoryForestRestoreFailedHealthChecksReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AcknowledgeClusterNotificationReply? AcknowledgeClusterNotification
        // GraphQL -> acknowledgeClusterNotification: AcknowledgeClusterNotificationReply! (type)
        public static string AcknowledgeClusterNotification(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "acknowledgeClusterNotification" + args + "\n{\n" + fs + "}\n";
        }
        public static object AcknowledgeClusterNotificationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AcknowledgeClusterNotificationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ActivateDataCategoryReply? ActivateDataCategory
        // GraphQL -> activateDataCategory: ActivateDataCategoryReply! (type)
        public static string ActivateDataCategory(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "activateDataCategory" + args + "\n{\n" + fs + "}\n";
        }
        public static object ActivateDataCategoryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ActivateDataCategoryReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ActivateDataTypeReply? ActivateDataType
        // GraphQL -> activateDataType: ActivateDataTypeReply! (type)
        public static string ActivateDataType(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "activateDataType" + args + "\n{\n" + fs + "}\n";
        }
        public static object ActivateDataTypeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ActivateDataTypeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ActivateDocumentAttributeReply? ActivateDocumentAttribute
        // GraphQL -> activateDocumentAttribute: ActivateDocumentAttributeReply! (type)
        public static string ActivateDocumentAttribute(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "activateDocumentAttribute" + args + "\n{\n" + fs + "}\n";
        }
        public static object ActivateDocumentAttributeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ActivateDocumentAttributeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? AddAdGroupsToHierarchy
        // GraphQL -> addAdGroupsToHierarchy: RequestStatus! (type)
        public static string AddAdGroupsToHierarchy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAdGroupsToHierarchy" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAdGroupsToHierarchyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAgentCloudPolicyPacksReply? AddAgentCloudPolicyPacks
        // GraphQL -> addAgentCloudPolicyPacks: AddAgentCloudPolicyPacksReply! (type)
        public static string AddAgentCloudPolicyPacks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAgentCloudPolicyPacks" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAgentCloudPolicyPacksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAgentCloudPolicyPacksReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAndJoinSmbDomainReply? AddAndJoinSmbDomain
        // GraphQL -> addAndJoinSmbDomain: AddAndJoinSmbDomainReply! (type)
        public static string AddAndJoinSmbDomain(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAndJoinSmbDomain" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAndJoinSmbDomainFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAndJoinSmbDomainReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAwsAuthenticationServerBasedCloudAccountReply? AddAwsAuthenticationServerBasedCloudAccount
        // GraphQL -> addAwsAuthenticationServerBasedCloudAccount: AddAwsAuthenticationServerBasedCloudAccountReply! (type)
        public static string AddAwsAuthenticationServerBasedCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAwsAuthenticationServerBasedCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAwsAuthenticationServerBasedCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAwsAuthenticationServerBasedCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAwsIamUserBasedCloudAccountReply? AddAwsIamUserBasedCloudAccount
        // GraphQL -> addAwsIamUserBasedCloudAccount: AddAwsIamUserBasedCloudAccountReply! (type)
        public static string AddAwsIamUserBasedCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAwsIamUserBasedCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAwsIamUserBasedCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAwsIamUserBasedCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAwsKmsReply? AddAwsKms
        // GraphQL -> addAwsKms: AddAwsKmsReply! (type)
        public static string AddAwsKms(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAwsKms" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAwsKmsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAwsKmsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAwsKmsWithCloudAccountReply? AddAwsKmsWithCloudAccount
        // GraphQL -> addAwsKmsWithCloudAccount: AddAwsKmsWithCloudAccountReply! (type)
        public static string AddAwsKmsWithCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAwsKmsWithCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAwsKmsWithCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAwsKmsWithCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAzureCloudAccountReply? AddAzureCloudAccount
        // GraphQL -> addAzureCloudAccount: AddAzureCloudAccountReply! (type)
        public static string AddAzureCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAzureCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAzureCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAzureCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAzureCloudAccountExocomputeConfigurationsReply? AddAzureCloudAccountExocomputeConfigurations
        // GraphQL -> addAzureCloudAccountExocomputeConfigurations: AddAzureCloudAccountExocomputeConfigurationsReply! (type)
        public static string AddAzureCloudAccountExocomputeConfigurations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAzureCloudAccountExocomputeConfigurations" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAzureCloudAccountExocomputeConfigurationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAzureCloudAccountExocomputeConfigurationsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAzureCloudAccountWithoutOauthReply? AddAzureCloudAccountWithoutOauth
        // GraphQL -> addAzureCloudAccountWithoutOauth: AddAzureCloudAccountWithoutOauthReply! (type)
        public static string AddAzureCloudAccountWithoutOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAzureCloudAccountWithoutOauth" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAzureCloudAccountWithoutOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAzureCloudAccountWithoutOauthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddAzureKeyVaultKmsReply? AddAzureKeyVaultKms
        // GraphQL -> addAzureKeyVaultKms: AddAzureKeyVaultKmsReply! (type)
        public static string AddAzureKeyVaultKms(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addAzureKeyVaultKms" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddAzureKeyVaultKmsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddAzureKeyVaultKmsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddCloudDirectKerberosCredentialReply? AddCloudDirectKerberosCredential
        // GraphQL -> addCloudDirectKerberosCredential: AddCloudDirectKerberosCredentialReply! (type)
        public static string AddCloudDirectKerberosCredential(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addCloudDirectKerberosCredential" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddCloudDirectKerberosCredentialFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddCloudDirectKerberosCredentialReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddCloudDirectSharesToSystemReply? AddCloudDirectSharesToSystem
        // GraphQL -> addCloudDirectSharesToSystem: AddCloudDirectSharesToSystemReply! (type)
        public static string AddCloudDirectSharesToSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addCloudDirectSharesToSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddCloudDirectSharesToSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddCloudDirectSharesToSystemReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddCloudDirectSystemReply? AddCloudDirectSystem
        // GraphQL -> addCloudDirectSystem: AddCloudDirectSystemReply! (type)
        public static string AddCloudDirectSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addCloudDirectSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddCloudDirectSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddCloudDirectSystemReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddCloudNativeSqlServerBackupCredentialsReply? AddCloudNativeSqlServerBackupCredentials
        // GraphQL -> addCloudNativeSqlServerBackupCredentials: AddCloudNativeSqlServerBackupCredentialsReply! (type)
        public static string AddCloudNativeSqlServerBackupCredentials(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addCloudNativeSqlServerBackupCredentials" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddCloudNativeSqlServerBackupCredentialsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddCloudNativeSqlServerBackupCredentialsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddClusterCertificateReply? AddClusterCertificate
        // GraphQL -> addClusterCertificate: AddClusterCertificateReply! (type)
        public static string AddClusterCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addClusterCertificate" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddClusterCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddClusterCertificateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddClusterNodesReply? AddClusterNodes
        // GraphQL -> addClusterNodes: AddClusterNodesReply! (type)
        public static string AddClusterNodes(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nAddClusterNodesInput: $AddClusterNodesInput\n)";
            return "addClusterNodes" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddClusterNodesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddClusterNodesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddClusterRouteReply? AddClusterRoute
        // GraphQL -> addClusterRoute: AddClusterRouteReply! (type)
        public static string AddClusterRoute(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addClusterRoute" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddClusterRouteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddClusterRouteReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddConfiguredGroupToHierarchyReply? AddConfiguredGroupToHierarchy
        // GraphQL -> addConfiguredGroupToHierarchy: AddConfiguredGroupToHierarchyReply! (type)
        public static string AddConfiguredGroupToHierarchy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addConfiguredGroupToHierarchy" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddConfiguredGroupToHierarchyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddConfiguredGroupToHierarchyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddCrossAccountServiceConsumerReply? AddCrossAccountServiceConsumer
        // GraphQL -> addCrossAccountServiceConsumer: AddCrossAccountServiceConsumerReply! (type)
        public static string AddCrossAccountServiceConsumer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addCrossAccountServiceConsumer" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddCrossAccountServiceConsumerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddCrossAccountServiceConsumerReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddCustomIntelFeedReply? AddCustomIntelFeed
        // GraphQL -> addCustomIntelFeed: AddCustomIntelFeedReply! (type)
        public static string AddCustomIntelFeed(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addCustomIntelFeed" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddCustomIntelFeedFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddCustomIntelFeedReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddDb2InstanceReply? AddDb2Instance
        // GraphQL -> addDb2Instance: AddDb2InstanceReply! (type)
        public static string AddDb2Instance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addDb2Instance" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddDb2InstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddDb2InstanceReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddGcpCloudAccountManualAuthProjectReply? AddGcpCloudAccountManualAuthProject
        // GraphQL -> addGcpCloudAccountManualAuthProject: AddGcpCloudAccountManualAuthProjectReply! (type)
        public static string AddGcpCloudAccountManualAuthProject(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addGcpCloudAccountManualAuthProject" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddGcpCloudAccountManualAuthProjectFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddGcpCloudAccountManualAuthProjectReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddGlobalCertificateReply? AddGlobalCertificate
        // GraphQL -> addGlobalCertificate: AddGlobalCertificateReply! (type)
        public static string AddGlobalCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addGlobalCertificate" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddGlobalCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddGlobalCertificateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddIdentityProviderReply? AddIdentityProvider
        // GraphQL -> addIdentityProvider: AddIdentityProviderReply! (type)
        public static string AddIdentityProvider(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addIdentityProvider" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddIdentityProviderFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddIdentityProviderReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> K8sClusterSummary? AddK8sCluster
        // GraphQL -> addK8sCluster: K8sClusterSummary! (type)
        public static string AddK8sCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addK8sCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddK8sClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new K8sClusterSummary() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> K8sProtectionSetSummary? AddK8sProtectionSet
        // GraphQL -> addK8sProtectionSet: K8sProtectionSetSummary! (type)
        public static string AddK8sProtectionSet(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addK8sProtectionSet" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddK8sProtectionSetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new K8sProtectionSetSummary() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddManagedVolumeReply? AddManagedVolume
        // GraphQL -> addManagedVolume: AddManagedVolumeReply! (type)
        public static string AddManagedVolume(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addManagedVolume" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddManagedVolumeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddManagedVolumeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddMongoSourceReply? AddMongoSource
        // GraphQL -> addMongoSource: AddMongoSourceReply! (type)
        public static string AddMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddMongoSourceReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkRegisterHostAsyncReply? AddMssqlHost
        // GraphQL -> addMssqlHost: BulkRegisterHostAsyncReply! (type)
        public static string AddMssqlHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addMssqlHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddMssqlHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkRegisterHostAsyncReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddMysqldbInstanceResponse? AddMysqlInstance
        // GraphQL -> addMysqlInstance: AddMysqldbInstanceResponse! (type)
        public static string AddMysqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addMysqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddMysqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddMysqldbInstanceResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CcProvisionJobReply? AddNodesToCloudCluster
        // GraphQL -> addNodesToCloudCluster: CcProvisionJobReply! (type)
        public static string AddNodesToCloudCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addNodesToCloudCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddNodesToCloudClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CcProvisionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddO365OrgResponse? AddO365Org
        // GraphQL -> addO365Org: AddO365OrgResponse! (type)
        public static string AddO365Org(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addO365Org" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddO365OrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddO365OrgResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddOpsManagerMongoSourceResponse? AddOpsManagerManagedMongoSource
        // GraphQL -> addOpsManagerManagedMongoSource: AddOpsManagerMongoSourceResponse! (type)
        public static string AddOpsManagerManagedMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addOpsManagerManagedMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddOpsManagerManagedMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddOpsManagerMongoSourceResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddPostgreSqlDbClusterReply? AddPostgreSqlDbCluster
        // GraphQL -> addPostgreSQLDbCluster: AddPostgreSqlDbClusterReply! (type)
        public static string AddPostgreSqlDbCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addPostgreSQLDbCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddPostgreSqlDbClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddPostgreSqlDbClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddSapHanaSystemReply? AddSapHanaSystem
        // GraphQL -> addSapHanaSystem: AddSapHanaSystemReply! (type)
        public static string AddSapHanaSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addSapHanaSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddSapHanaSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddSapHanaSystemReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddSecureAuthAzureKeyVaultReply? AddSecureAuthAzureKeyVault
        // GraphQL -> addSecureAuthAzureKeyVault: AddSecureAuthAzureKeyVaultReply! (type)
        public static string AddSecureAuthAzureKeyVault(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addSecureAuthAzureKeyVault" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddSecureAuthAzureKeyVaultFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddSecureAuthAzureKeyVaultReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? AddStorageArrayV1
        // GraphQL -> addStorageArrayV1: AsyncRequestStatus! (type)
        public static string AddStorageArrayV1(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addStorageArrayV1" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddStorageArrayV1FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddStorageArraysReply? AddStorageArrays
        // GraphQL -> addStorageArrays: AddStorageArraysReply! (type)
        public static string AddStorageArrays(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addStorageArrays" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddStorageArraysFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddStorageArraysReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddSupportCaseCommentReply? AddSupportCaseComment
        // GraphQL -> addSupportCaseComment: AddSupportCaseCommentReply! (type)
        public static string AddSupportCaseComment(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addSupportCaseComment" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddSupportCaseCommentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddSupportCaseCommentReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddSyslogExportRuleReply? AddSyslogExportRule
        // GraphQL -> addSyslogExportRule: AddSyslogExportRuleReply! (type)
        public static string AddSyslogExportRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addSyslogExportRule" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddSyslogExportRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddSyslogExportRuleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? AddVlan
        // GraphQL -> addVlan: ResponseSuccess! (type)
        public static string AddVlan(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addVlan" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddVlanFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddVmAppConsistentSpecsReply? AddVmAppConsistentSpecs
        // GraphQL -> addVmAppConsistentSpecs: AddVmAppConsistentSpecsReply! (type)
        public static string AddVmAppConsistentSpecs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "addVmAppConsistentSpecs" + args + "\n{\n" + fs + "}\n";
        }
        public static object AddVmAppConsistentSpecsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddVmAppConsistentSpecsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AirUpdateMcpGatewayReply? AirUpdateMcpGateway
        // GraphQL -> airUpdateMcpGateway: AirUpdateMcpGatewayReply! (type)
        public static string AirUpdateMcpGateway(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "airUpdateMcpGateway" + args + "\n{\n" + fs + "}\n";
        }
        public static object AirUpdateMcpGatewayFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AirUpdateMcpGatewayReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AnalyzeO365MvbReply? AnalyzeO365Mvb
        // GraphQL -> analyzeO365Mvb: AnalyzeO365MvbReply! (type)
        public static string AnalyzeO365Mvb(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "analyzeO365Mvb" + args + "\n{\n" + fs + "}\n";
        }
        public static object AnalyzeO365MvbFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AnalyzeO365MvbReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ApproveRcvPrivateEndpointReply? ApproveRcvPrivateEndpoint
        // GraphQL -> approveRcvPrivateEndpoint: ApproveRcvPrivateEndpointReply! (type)
        public static string ApproveRcvPrivateEndpoint(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "approveRcvPrivateEndpoint" + args + "\n{\n" + fs + "}\n";
        }
        public static object ApproveRcvPrivateEndpointFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ApproveRcvPrivateEndpointReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ArchiveK8sClusterReply? ArchiveK8sCluster
        // GraphQL -> archiveK8sCluster: ArchiveK8sClusterReply! (type)
        public static string ArchiveK8sCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "archiveK8sCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object ArchiveK8sClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ArchiveK8sClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AssignCloudAccountToClusterReply? AssignCloudAccountToCluster
        // GraphQL -> assignCloudAccountToCluster: AssignCloudAccountToClusterReply! (type)
        public static string AssignCloudAccountToCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignCloudAccountToCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignCloudAccountToClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AssignCloudAccountToClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AssignCloudDirectCopyScheduleReply? AssignCloudDirectCopySchedule
        // GraphQL -> assignCloudDirectCopySchedule: AssignCloudDirectCopyScheduleReply! (type)
        public static string AssignCloudDirectCopySchedule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignCloudDirectCopySchedule" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignCloudDirectCopyScheduleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AssignCloudDirectCopyScheduleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? AssignMssqlSlaDomainProperties
        // GraphQL -> assignMssqlSlaDomainProperties: ResponseSuccess! (type)
        public static string AssignMssqlSlaDomainProperties(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignMssqlSlaDomainProperties" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignMssqlSlaDomainPropertiesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AssignMssqlSlaDomainPropertiesAsyncReply? AssignMssqlSlaDomainPropertiesAsync
        // GraphQL -> assignMssqlSlaDomainPropertiesAsync: AssignMssqlSlaDomainPropertiesAsyncReply! (type)
        public static string AssignMssqlSlaDomainPropertiesAsync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignMssqlSlaDomainPropertiesAsync" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignMssqlSlaDomainPropertiesAsyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AssignMssqlSlaDomainPropertiesAsyncReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SlaAssignResult? AssignRetentionSlaToSnappables
        // GraphQL -> assignRetentionSLAToSnappables: SlaAssignResult! (type)
        public static string AssignRetentionSlaToSnappables(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nglobalSlaOptionalFid: $globalSlaOptionalFid\nglobalSlaAssignType: $globalSlaAssignType\nobjectIds: $objectIds\napplicableSnappableType: $applicableSnappableType\nshouldApplyToNonPolicySnapshots: $shouldApplyToNonPolicySnapshots\nuserNote: $userNote\n)";
            return "assignRetentionSLAToSnappables" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignRetentionSlaToSnappablesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SlaAssignResult() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SlaAssignResult? AssignRetentionSlaToSnapshots
        // GraphQL -> assignRetentionSLAToSnapshots: SlaAssignResult! (type)
        public static string AssignRetentionSlaToSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nglobalSlaOptionalFid: $globalSlaOptionalFid\nglobalSlaAssignType: $globalSlaAssignType\nsnapshotFids: $snapshotFids\nuserNote: $userNote\n)";
            return "assignRetentionSLAToSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignRetentionSlaToSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SlaAssignResult() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SlaAssignResult? AssignSla
        // GraphQL -> assignSla: SlaAssignResult! (type)
        public static string AssignSla(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignSla" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignSlaFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SlaAssignResult() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? AssignSlaToMongoDbCollection
        // GraphQL -> assignSlaToMongoDbCollection: AsyncRequestStatus! (type)
        public static string AssignSlaToMongoDbCollection(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "assignSlaToMongoDbCollection" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignSlaToMongoDbCollectionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<SlaAssignResult>? AssignSlasForSnappableHierarchies
        // GraphQL -> assignSlasForSnappableHierarchies: [SlaAssignResult!]! (type)
        public static string AssignSlasForSnappableHierarchies(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nglobalSlaOptionalFid: $globalSlaOptionalFid\nglobalSlaAssignType: $globalSlaAssignType\nobjectIds: $objectIds\napplicableSnappableTypes: $applicableSnappableTypes\nshouldApplyToExistingSnapshots: $shouldApplyToExistingSnapshots\nshouldApplyToNonPolicySnapshots: $shouldApplyToNonPolicySnapshots\nglobalExistingSnapshotRetention: $globalExistingSnapshotRetention\nuserNote: $userNote\n)";
            return "assignSlasForSnappableHierarchies" + args + "\n{\n" + fs + "}\n";
        }
        public static object AssignSlasForSnappableHierarchiesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<SlaAssignResult>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AwsCloudAccountsMigrateInitiateReply? AwsCloudAccountsMigrateInitiate
        // GraphQL -> awsCloudAccountsMigrateInitiate: AwsCloudAccountsMigrateInitiateReply! (type)
        public static string AwsCloudAccountsMigrateInitiate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "awsCloudAccountsMigrateInitiate" + args + "\n{\n" + fs + "}\n";
        }
        public static object AwsCloudAccountsMigrateInitiateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AwsCloudAccountsMigrateInitiateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AwsExocomputeClusterConnectReply? AwsExocomputeClusterConnect
        // GraphQL -> awsExocomputeClusterConnect: AwsExocomputeClusterConnectReply! (type)
        public static string AwsExocomputeClusterConnect(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "awsExocomputeClusterConnect" + args + "\n{\n" + fs + "}\n";
        }
        public static object AwsExocomputeClusterConnectFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AwsExocomputeClusterConnectReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AzureCloudAccountAddWithCustomerAppInitiateReply? AzureCloudAccountAddWithCustomerAppInitiate
        // GraphQL -> azureCloudAccountAddWithCustomerAppInitiate: AzureCloudAccountAddWithCustomerAppInitiateReply! (type)
        public static string AzureCloudAccountAddWithCustomerAppInitiate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "azureCloudAccountAddWithCustomerAppInitiate" + args + "\n{\n" + fs + "}\n";
        }
        public static object AzureCloudAccountAddWithCustomerAppInitiateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AzureCloudAccountAddWithCustomerAppInitiateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? AzureOauthConsentComplete
        // GraphQL -> azureOauthConsentComplete: RequestStatus! (type)
        public static string AzureOauthConsentComplete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "azureOauthConsentComplete" + args + "\n{\n" + fs + "}\n";
        }
        public static object AzureOauthConsentCompleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AzureOauthConsentKickoffReply? AzureOauthConsentKickoff
        // GraphQL -> azureOauthConsentKickoff: AzureOauthConsentKickoffReply! (type)
        public static string AzureOauthConsentKickoff(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "azureOauthConsentKickoff" + args + "\n{\n" + fs + "}\n";
        }
        public static object AzureOauthConsentKickoffFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AzureOauthConsentKickoffReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? BackupAzureAdDirectory
        // GraphQL -> backupAzureAdDirectory: [CreateOnDemandJobReply!]! (type)
        public static string BackupAzureAdDirectory(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupAzureAdDirectory" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupAzureAdDirectoryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BackupDevOpsRepositoryReply? BackupDevOpsRepository
        // GraphQL -> backupDevOpsRepository: BackupDevOpsRepositoryReply! (type)
        public static string BackupDevOpsRepository(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupDevOpsRepository" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupDevOpsRepositoryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BackupDevOpsRepositoryReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? BackupM365Mailbox
        // GraphQL -> backupM365Mailbox: [CreateOnDemandJobReply!]! (type)
        public static string BackupM365Mailbox(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupM365Mailbox" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupM365MailboxFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? BackupM365Onedrive
        // GraphQL -> backupM365Onedrive: [CreateOnDemandJobReply!]! (type)
        public static string BackupM365Onedrive(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupM365Onedrive" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupM365OnedriveFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? BackupM365SharepointDrive
        // GraphQL -> backupM365SharepointDrive: [CreateOnDemandJobReply!]! (type)
        public static string BackupM365SharepointDrive(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupM365SharepointDrive" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupM365SharepointDriveFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? BackupM365Team
        // GraphQL -> backupM365Team: [CreateOnDemandJobReply!]! (type)
        public static string BackupM365Team(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupM365Team" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupM365TeamFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? BackupO365Mailbox
        // GraphQL -> backupO365Mailbox: BatchAsyncJobStatus! (type)
        public static string BackupO365Mailbox(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nmailboxIds: $mailboxIds\n)";
            return "backupO365Mailbox" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupO365MailboxFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? BackupO365Onedrive
        // GraphQL -> backupO365Onedrive: BatchAsyncJobStatus! (type)
        public static string BackupO365Onedrive(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupO365Onedrive" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupO365OnedriveFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? BackupO365SharePointSite
        // GraphQL -> backupO365SharePointSite: CreateOnDemandJobReply! (type)
        public static string BackupO365SharePointSite(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupO365SharePointSite" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupO365SharePointSiteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? BackupO365SharepointDrive
        // GraphQL -> backupO365SharepointDrive: BatchAsyncJobStatus! (type)
        public static string BackupO365SharepointDrive(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupO365SharepointDrive" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupO365SharepointDriveFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? BackupO365SharepointList
        // GraphQL -> backupO365SharepointList: CreateOnDemandJobReply! (type)
        public static string BackupO365SharepointList(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupO365SharepointList" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupO365SharepointListFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? BackupO365Team
        // GraphQL -> backupO365Team: BatchAsyncJobStatus! (type)
        public static string BackupO365Team(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "backupO365Team" + args + "\n{\n" + fs + "}\n";
        }
        public static object BackupO365TeamFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchExportHypervVmReply? BatchExportHypervVm
        // GraphQL -> batchExportHypervVm: BatchExportHypervVmReply! (type)
        public static string BatchExportHypervVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchExportHypervVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchExportHypervVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchExportHypervVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchExportNutanixVmReply? BatchExportNutanixVm
        // GraphQL -> batchExportNutanixVm: BatchExportNutanixVmReply! (type)
        public static string BatchExportNutanixVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchExportNutanixVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchExportNutanixVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchExportNutanixVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchInstantRecoverHypervVmReply? BatchInstantRecoverHypervVm
        // GraphQL -> batchInstantRecoverHypervVm: BatchInstantRecoverHypervVmReply! (type)
        public static string BatchInstantRecoverHypervVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchInstantRecoverHypervVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchInstantRecoverHypervVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchInstantRecoverHypervVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchMountHypervVmReply? BatchMountHypervVm
        // GraphQL -> batchMountHypervVm: BatchMountHypervVmReply! (type)
        public static string BatchMountHypervVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchMountHypervVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchMountHypervVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchMountHypervVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchMountNutanixVmReply? BatchMountNutanixVm
        // GraphQL -> batchMountNutanixVm: BatchMountNutanixVmReply! (type)
        public static string BatchMountNutanixVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchMountNutanixVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchMountNutanixVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchMountNutanixVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchOnDemandBackupHypervVmReply? BatchOnDemandBackupHypervVm
        // GraphQL -> batchOnDemandBackupHypervVm: BatchOnDemandBackupHypervVmReply! (type)
        public static string BatchOnDemandBackupHypervVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchOnDemandBackupHypervVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchOnDemandBackupHypervVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchOnDemandBackupHypervVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchQuarantineSnapshotReply? BatchQuarantineSnapshot
        // GraphQL -> batchQuarantineSnapshot: BatchQuarantineSnapshotReply! (type)
        public static string BatchQuarantineSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchQuarantineSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchQuarantineSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchQuarantineSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? BatchRefreshDomains
        // GraphQL -> batchRefreshDomains: BatchAsyncRequestStatus! (type)
        public static string BatchRefreshDomains(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ndomainFids: $domainFids\n)";
            return "batchRefreshDomains" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchRefreshDomainsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchReleaseFromQuarantineSnapshotReply? BatchReleaseFromQuarantineSnapshot
        // GraphQL -> batchReleaseFromQuarantineSnapshot: BatchReleaseFromQuarantineSnapshotReply! (type)
        public static string BatchReleaseFromQuarantineSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchReleaseFromQuarantineSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchReleaseFromQuarantineSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchReleaseFromQuarantineSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchTriggerExocomputeHealthCheckReply? BatchTriggerExocomputeHealthCheck
        // GraphQL -> batchTriggerExocomputeHealthCheck: BatchTriggerExocomputeHealthCheckReply! (type)
        public static string BatchTriggerExocomputeHealthCheck(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "batchTriggerExocomputeHealthCheck" + args + "\n{\n" + fs + "}\n";
        }
        public static object BatchTriggerExocomputeHealthCheckFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchTriggerExocomputeHealthCheckReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BeginManagedVolumeSnapshotReply? BeginManagedVolumeSnapshot
        // GraphQL -> beginManagedVolumeSnapshot: BeginManagedVolumeSnapshotReply! (type)
        public static string BeginManagedVolumeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "beginManagedVolumeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object BeginManagedVolumeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BeginManagedVolumeSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BrowseMssqlDatabaseSnapshotReply? BrowseMssqlDatabaseSnapshot
        // GraphQL -> browseMssqlDatabaseSnapshot: BrowseMssqlDatabaseSnapshotReply! (type)
        public static string BrowseMssqlDatabaseSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "browseMssqlDatabaseSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object BrowseMssqlDatabaseSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BrowseMssqlDatabaseSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkAddKmipServerReply? BulkAddKmipServer
        // GraphQL -> bulkAddKmipServer: BulkAddKmipServerReply! (type)
        public static string BulkAddKmipServer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkAddKmipServer" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkAddKmipServerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkAddKmipServerReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkAddNasSharesReply? BulkAddNasShares
        // GraphQL -> bulkAddNasShares: BulkAddNasSharesReply! (type)
        public static string BulkAddNasShares(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkAddNasShares" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkAddNasSharesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkAddNasSharesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkCreateFilesetTemplatesReply? BulkCreateFilesetTemplates
        // GraphQL -> bulkCreateFilesetTemplates: BulkCreateFilesetTemplatesReply! (type)
        public static string BulkCreateFilesetTemplates(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkCreateFilesetTemplates" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkCreateFilesetTemplatesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkCreateFilesetTemplatesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkCreateFilesetsReply? BulkCreateFilesets
        // GraphQL -> bulkCreateFilesets: BulkCreateFilesetsReply! (type)
        public static string BulkCreateFilesets(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkCreateFilesets" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkCreateFilesetsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkCreateFilesetsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? BulkCreateFusionComputeVmBackup
        // GraphQL -> bulkCreateFusionComputeVmBackup: BatchAsyncRequestStatus! (type)
        public static string BulkCreateFusionComputeVmBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkCreateFusionComputeVmBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkCreateFusionComputeVmBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkCreateNasFilesetsReply? BulkCreateNasFilesets
        // GraphQL -> bulkCreateNasFilesets: BulkCreateNasFilesetsReply! (type)
        public static string BulkCreateNasFilesets(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkCreateNasFilesets" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkCreateNasFilesetsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkCreateNasFilesetsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? BulkCreateOnDemandMssqlBackup
        // GraphQL -> bulkCreateOnDemandMssqlBackup: AsyncRequestStatus! (type)
        public static string BulkCreateOnDemandMssqlBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkCreateOnDemandMssqlBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkCreateOnDemandMssqlBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkDeleteAwsCloudAccountWithoutCftReply? BulkDeleteAwsCloudAccountWithoutCft
        // GraphQL -> bulkDeleteAwsCloudAccountWithoutCft: BulkDeleteAwsCloudAccountWithoutCftReply! (type)
        public static string BulkDeleteAwsCloudAccountWithoutCft(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteAwsCloudAccountWithoutCft" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkDeleteAwsCloudAccountWithoutCftFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkDeleteAwsCloudAccountWithoutCftReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? BulkDeleteFailoverCluster
        // GraphQL -> bulkDeleteFailoverCluster: ResponseSuccess! (type)
        public static string BulkDeleteFailoverCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteFailoverCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkDeleteFailoverClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? BulkDeleteFailoverClusterApp
        // GraphQL -> bulkDeleteFailoverClusterApp: ResponseSuccess! (type)
        public static string BulkDeleteFailoverClusterApp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteFailoverClusterApp" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkDeleteFailoverClusterAppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? BulkDeleteFileset
        // GraphQL -> bulkDeleteFileset: ResponseSuccess! (type)
        public static string BulkDeleteFileset(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteFileset" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkDeleteFilesetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? BulkDeleteFilesetTemplate
        // GraphQL -> bulkDeleteFilesetTemplate: ResponseSuccess! (type)
        public static string BulkDeleteFilesetTemplate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteFilesetTemplate" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkDeleteFilesetTemplateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? BulkDeleteHost
        // GraphQL -> bulkDeleteHost: ResponseSuccess! (type)
        public static string BulkDeleteHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkDeleteHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? BulkDeleteNasSystems
        // GraphQL -> bulkDeleteNasSystems: BatchAsyncRequestStatus! (type)
        public static string BulkDeleteNasSystems(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkDeleteNasSystems" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkDeleteNasSystemsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? BulkExportMssqlDatabases
        // GraphQL -> bulkExportMssqlDatabases: AsyncRequestStatus! (type)
        public static string BulkExportMssqlDatabases(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkExportMssqlDatabases" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkExportMssqlDatabasesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkGenerateFilesetBackupReportReply? BulkGenerateFilesetBackupReport
        // GraphQL -> bulkGenerateFilesetBackupReport: BulkGenerateFilesetBackupReportReply! (type)
        public static string BulkGenerateFilesetBackupReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkGenerateFilesetBackupReport" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkGenerateFilesetBackupReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkGenerateFilesetBackupReportReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ToggleObjectPauseRes? BulkObjectPause
        // GraphQL -> bulkObjectPause: ToggleObjectPauseRes! (type)
        public static string BulkObjectPause(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nToggleObjectPause: $ToggleObjectPause\n)";
            return "bulkObjectPause" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkObjectPauseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ToggleObjectPauseRes() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkOnDemandSnapshotNutanixVmReply? BulkOnDemandSnapshotNutanixVm
        // GraphQL -> bulkOnDemandSnapshotNutanixVm: BulkOnDemandSnapshotNutanixVmReply! (type)
        public static string BulkOnDemandSnapshotNutanixVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkOnDemandSnapshotNutanixVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkOnDemandSnapshotNutanixVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkOnDemandSnapshotNutanixVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? BulkRecoverSapHanaDatabases
        // GraphQL -> bulkRecoverSapHanaDatabases: AsyncRequestStatus! (type)
        public static string BulkRecoverSapHanaDatabases(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkRecoverSapHanaDatabases" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkRecoverSapHanaDatabasesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkRefreshHostsReply? BulkRefreshHosts
        // GraphQL -> bulkRefreshHosts: BulkRefreshHostsReply! (type)
        public static string BulkRefreshHosts(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkRefreshHosts" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkRefreshHostsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkRefreshHostsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkRegisterHostReply? BulkRegisterHost
        // GraphQL -> bulkRegisterHost: BulkRegisterHostReply! (type)
        public static string BulkRegisterHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkRegisterHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkRegisterHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkRegisterHostReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkRegisterHostAsyncReply? BulkRegisterHostAsync
        // GraphQL -> bulkRegisterHostAsync: BulkRegisterHostAsyncReply! (type)
        public static string BulkRegisterHostAsync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkRegisterHostAsync" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkRegisterHostAsyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkRegisterHostAsyncReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkRegisterSecondaryHostsReply? BulkRegisterSecondaryHosts
        // GraphQL -> bulkRegisterSecondaryHosts: BulkRegisterSecondaryHostsReply! (type)
        public static string BulkRegisterSecondaryHosts(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkRegisterSecondaryHosts" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkRegisterSecondaryHostsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkRegisterSecondaryHostsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkRotateClusterEncryptionKeyReply? BulkRotateClusterEncryptionKey
        // GraphQL -> bulkRotateClusterEncryptionKey: BulkRotateClusterEncryptionKeyReply! (type)
        public static string BulkRotateClusterEncryptionKey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkRotateClusterEncryptionKey" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkRotateClusterEncryptionKeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkRotateClusterEncryptionKeyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? BulkTierExistingSnapshots
        // GraphQL -> bulkTierExistingSnapshots: AsyncRequestStatus! (type)
        public static string BulkTierExistingSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkTierExistingSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkTierExistingSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> V1BulkUpdateExchangeDagResponse? BulkUpdateExchangeDag
        // GraphQL -> bulkUpdateExchangeDag: V1BulkUpdateExchangeDagResponse! (type)
        public static string BulkUpdateExchangeDag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateExchangeDag" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateExchangeDagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new V1BulkUpdateExchangeDagResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateFilesetTemplateReply? BulkUpdateFilesetTemplate
        // GraphQL -> bulkUpdateFilesetTemplate: BulkUpdateFilesetTemplateReply! (type)
        public static string BulkUpdateFilesetTemplate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateFilesetTemplate" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateFilesetTemplateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateFilesetTemplateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateHostReply? BulkUpdateHost
        // GraphQL -> bulkUpdateHost: BulkUpdateHostReply! (type)
        public static string BulkUpdateHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateHostReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateMssqlAvailabilityGroupReply? BulkUpdateMssqlAvailabilityGroup
        // GraphQL -> bulkUpdateMssqlAvailabilityGroup: BulkUpdateMssqlAvailabilityGroupReply! (type)
        public static string BulkUpdateMssqlAvailabilityGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateMssqlAvailabilityGroup" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateMssqlAvailabilityGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateMssqlAvailabilityGroupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateMssqlDbsReply? BulkUpdateMssqlDbs
        // GraphQL -> bulkUpdateMssqlDbs: BulkUpdateMssqlDbsReply! (type)
        public static string BulkUpdateMssqlDbs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateMssqlDbs" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateMssqlDbsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateMssqlDbsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateMssqlInstanceReply? BulkUpdateMssqlInstance
        // GraphQL -> bulkUpdateMssqlInstance: BulkUpdateMssqlInstanceReply! (type)
        public static string BulkUpdateMssqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateMssqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateMssqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateMssqlInstanceReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateMssqlPropertiesOnHostReply? BulkUpdateMssqlPropertiesOnHost
        // GraphQL -> bulkUpdateMssqlPropertiesOnHost: BulkUpdateMssqlPropertiesOnHostReply! (type)
        public static string BulkUpdateMssqlPropertiesOnHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateMssqlPropertiesOnHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateMssqlPropertiesOnHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateMssqlPropertiesOnHostReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateMssqlPropertiesOnWindowsClusterReply? BulkUpdateMssqlPropertiesOnWindowsCluster
        // GraphQL -> bulkUpdateMssqlPropertiesOnWindowsCluster: BulkUpdateMssqlPropertiesOnWindowsClusterReply! (type)
        public static string BulkUpdateMssqlPropertiesOnWindowsCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateMssqlPropertiesOnWindowsCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateMssqlPropertiesOnWindowsClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateMssqlPropertiesOnWindowsClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateNasSharesReply? BulkUpdateNasShares
        // GraphQL -> bulkUpdateNasShares: BulkUpdateNasSharesReply! (type)
        public static string BulkUpdateNasShares(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateNasShares" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateNasSharesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateNasSharesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateOracleDatabasesReply? BulkUpdateOracleDatabases
        // GraphQL -> bulkUpdateOracleDatabases: BulkUpdateOracleDatabasesReply! (type)
        public static string BulkUpdateOracleDatabases(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateOracleDatabases" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateOracleDatabasesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateOracleDatabasesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateOracleHostsReply? BulkUpdateOracleHosts
        // GraphQL -> bulkUpdateOracleHosts: BulkUpdateOracleHostsReply! (type)
        public static string BulkUpdateOracleHosts(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateOracleHosts" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateOracleHostsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateOracleHostsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateOracleRacsReply? BulkUpdateOracleRacs
        // GraphQL -> bulkUpdateOracleRacs: BulkUpdateOracleRacsReply! (type)
        public static string BulkUpdateOracleRacs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateOracleRacs" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateOracleRacsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateOracleRacsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BulkUpdateSupportTunnelReply? BulkUpdateSupportTunnel
        // GraphQL -> bulkUpdateSupportTunnel: BulkUpdateSupportTunnelReply! (type)
        public static string BulkUpdateSupportTunnel(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateSupportTunnel" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateSupportTunnelFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BulkUpdateSupportTunnelReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? BulkUpdateSystemConfig
        // GraphQL -> bulkUpdateSystemConfig: AsyncRequestStatus! (type)
        public static string BulkUpdateSystemConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "bulkUpdateSystemConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object BulkUpdateSystemConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StopJobInstanceReply? CancelActiveDirectoryForestRestore
        // GraphQL -> cancelActiveDirectoryForestRestore: StopJobInstanceReply! (type)
        public static string CancelActiveDirectoryForestRestore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cancelActiveDirectoryForestRestore" + args + "\n{\n" + fs + "}\n";
        }
        public static object CancelActiveDirectoryForestRestoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StopJobInstanceReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CancelJobReply? CancelDownloadPackage
        // GraphQL -> cancelDownloadPackage: CancelJobReply! (type)
        public static string CancelDownloadPackage(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nclusterUuid: $clusterUuid\n)";
            return "cancelDownloadPackage" + args + "\n{\n" + fs + "}\n";
        }
        public static object CancelDownloadPackageFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CancelJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CancelJobReply? CancelScheduledUpgrade
        // GraphQL -> cancelScheduledUpgrade: CancelJobReply! (type)
        public static string CancelScheduledUpgrade(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nclusterUuid: $clusterUuid\n)";
            return "cancelScheduledUpgrade" + args + "\n{\n" + fs + "}\n";
        }
        public static object CancelScheduledUpgradeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CancelJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? CancelTaskchain
        // GraphQL -> cancelTaskchain: RequestStatus! (type)
        public static string CancelTaskchain(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ntaskchainId: $taskchainId\n)";
            return "cancelTaskchain" + args + "\n{\n" + fs + "}\n";
        }
        public static object CancelTaskchainFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ChangeVfdOnHostReply? ChangeVfdOnHost
        // GraphQL -> changeVfdOnHost: ChangeVfdOnHostReply! (type)
        public static string ChangeVfdOnHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "changeVfdOnHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object ChangeVfdOnHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ChangeVfdOnHostReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CleanupRecoveriesReply? CleanupRecoveries
        // GraphQL -> cleanupRecoveries: CleanupRecoveriesReply! (type)
        public static string CleanupRecoveries(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cleanupRecoveries" + args + "\n{\n" + fs + "}\n";
        }
        public static object CleanupRecoveriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CleanupRecoveriesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ClearCloudNativeSqlServerBackupCredentialsReply? ClearCloudNativeSqlServerBackupCredentials
        // GraphQL -> clearCloudNativeSqlServerBackupCredentials: ClearCloudNativeSqlServerBackupCredentialsReply! (type)
        public static string ClearCloudNativeSqlServerBackupCredentials(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "clearCloudNativeSqlServerBackupCredentials" + args + "\n{\n" + fs + "}\n";
        }
        public static object ClearCloudNativeSqlServerBackupCredentialsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ClearCloudNativeSqlServerBackupCredentialsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ClearHostRbsNetworkLimitReply? ClearHostRbsNetworkLimit
        // GraphQL -> clearHostRbsNetworkLimit: ClearHostRbsNetworkLimitReply! (type)
        public static string ClearHostRbsNetworkLimit(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "clearHostRbsNetworkLimit" + args + "\n{\n" + fs + "}\n";
        }
        public static object ClearHostRbsNetworkLimitFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ClearHostRbsNetworkLimitReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloseSupportCaseReply? CloseSupportCase
        // GraphQL -> closeSupportCase: CloseSupportCaseReply! (type)
        public static string CloseSupportCase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "closeSupportCase" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloseSupportCaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloseSupportCaseReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloudDirectAddSubdirBackupReply? CloudDirectAddSubdirBackup
        // GraphQL -> cloudDirectAddSubdirBackup: CloudDirectAddSubdirBackupReply! (type)
        public static string CloudDirectAddSubdirBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectAddSubdirBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudDirectAddSubdirBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloudDirectAddSubdirBackupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloudDirectSetGlobalSmbAuthReply? CloudDirectSetGlobalSmbAuth
        // GraphQL -> cloudDirectSetGlobalSmbAuth: CloudDirectSetGlobalSmbAuthReply! (type)
        public static string CloudDirectSetGlobalSmbAuth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectSetGlobalSmbAuth" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudDirectSetGlobalSmbAuthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloudDirectSetGlobalSmbAuthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloudDirectSetKerberosEnforceConfigReply? CloudDirectSetKerberosEnforceConfig
        // GraphQL -> cloudDirectSetKerberosEnforceConfig: CloudDirectSetKerberosEnforceConfigReply! (type)
        public static string CloudDirectSetKerberosEnforceConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectSetKerberosEnforceConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudDirectSetKerberosEnforceConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloudDirectSetKerberosEnforceConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloudDirectSetWanThrottleSettingsReply? CloudDirectSetWanThrottleSettings
        // GraphQL -> cloudDirectSetWanThrottleSettings: CloudDirectSetWanThrottleSettingsReply! (type)
        public static string CloudDirectSetWanThrottleSettings(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectSetWanThrottleSettings" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudDirectSetWanThrottleSettingsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloudDirectSetWanThrottleSettingsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloudDirectSystemRescanReply? CloudDirectSystemRescan
        // GraphQL -> cloudDirectSystemRescan: CloudDirectSystemRescanReply! (type)
        public static string CloudDirectSystemRescan(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectSystemRescan" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudDirectSystemRescanFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloudDirectSystemRescanReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloudDirectValidateSubdirReply? CloudDirectValidateSubdir
        // GraphQL -> cloudDirectValidateSubdir: CloudDirectValidateSubdirReply! (type)
        public static string CloudDirectValidateSubdir(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudDirectValidateSubdir" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudDirectValidateSubdirFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloudDirectValidateSubdirReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CloudNativeCheckRbaConnectivityReply? CloudNativeCheckRbaConnectivity
        // GraphQL -> cloudNativeCheckRbaConnectivity: CloudNativeCheckRbaConnectivityReply! (type)
        public static string CloudNativeCheckRbaConnectivity(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudNativeCheckRbaConnectivity" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudNativeCheckRbaConnectivityFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CloudNativeCheckRbaConnectivityReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadFilesReply? CloudNativeDownloadFiles
        // GraphQL -> cloudNativeDownloadFiles: DownloadFilesReply! (type)
        public static string CloudNativeDownloadFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "cloudNativeDownloadFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object CloudNativeDownloadFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadFilesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CompleteAzureAdAppSetupReply? CompleteAzureAdAppSetup
        // GraphQL -> completeAzureAdAppSetup: CompleteAzureAdAppSetupReply! (type)
        public static string CompleteAzureAdAppSetup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "completeAzureAdAppSetup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CompleteAzureAdAppSetupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CompleteAzureAdAppSetupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CompleteAzureCloudAccountOauthReply? CompleteAzureCloudAccountOauth
        // GraphQL -> completeAzureCloudAccountOauth: CompleteAzureCloudAccountOauthReply! (type)
        public static string CompleteAzureCloudAccountOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "completeAzureCloudAccountOauth" + args + "\n{\n" + fs + "}\n";
        }
        public static object CompleteAzureCloudAccountOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CompleteAzureCloudAccountOauthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CompleteGitHubAppRegistrationReply? CompleteGitHubAppRegistration
        // GraphQL -> completeGitHubAppRegistration: CompleteGitHubAppRegistrationReply! (type)
        public static string CompleteGitHubAppRegistration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "completeGitHubAppRegistration" + args + "\n{\n" + fs + "}\n";
        }
        public static object CompleteGitHubAppRegistrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CompleteGitHubAppRegistrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CompleteUploadSessionReply? CompleteUploadSession
        // GraphQL -> completeUploadSession: CompleteUploadSessionReply! (type)
        public static string CompleteUploadSession(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "completeUploadSession" + args + "\n{\n" + fs + "}\n";
        }
        public static object CompleteUploadSessionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CompleteUploadSessionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> Db2ConfigureRestoreResponse? ConfigureDb2Restore
        // GraphQL -> configureDb2Restore: Db2ConfigureRestoreResponse! (type)
        public static string ConfigureDb2Restore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "configureDb2Restore" + args + "\n{\n" + fs + "}\n";
        }
        public static object ConfigureDb2RestoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new Db2ConfigureRestoreResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ConfigureLogExport
        // GraphQL -> configureLogExport: AsyncRequestStatus! (type)
        public static string ConfigureLogExport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "configureLogExport" + args + "\n{\n" + fs + "}\n";
        }
        public static object ConfigureLogExportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ConfigureSapHanaRestore
        // GraphQL -> configureSapHanaRestore: AsyncRequestStatus! (type)
        public static string ConfigureSapHanaRestore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "configureSapHanaRestore" + args + "\n{\n" + fs + "}\n";
        }
        public static object ConfigureSapHanaRestoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ConfirmPartUploadReply? ConfirmPartUpload
        // GraphQL -> confirmPartUpload: ConfirmPartUploadReply! (type)
        public static string ConfirmPartUpload(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "confirmPartUpload" + args + "\n{\n" + fs + "}\n";
        }
        public static object ConfirmPartUploadFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ConfirmPartUploadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateActiveDirectoryDownloadFilesJob
        // GraphQL -> createActiveDirectoryDownloadFilesJob: AsyncRequestStatus! (type)
        public static string CreateActiveDirectoryDownloadFilesJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createActiveDirectoryDownloadFilesJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateActiveDirectoryDownloadFilesJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateActiveDirectoryLiveMount
        // GraphQL -> createActiveDirectoryLiveMount: AsyncRequestStatus! (type)
        public static string CreateActiveDirectoryLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createActiveDirectoryLiveMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateActiveDirectoryLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateActiveDirectoryUnmount
        // GraphQL -> createActiveDirectoryUnmount: AsyncRequestStatus! (type)
        public static string CreateActiveDirectoryUnmount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createActiveDirectoryUnmount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateActiveDirectoryUnmountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateAgentCloudPoliciesReply? CreateAgentCloudPolicies
        // GraphQL -> createAgentCloudPolicies: CreateAgentCloudPoliciesReply! (type)
        public static string CreateAgentCloudPolicies(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAgentCloudPolicies" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAgentCloudPoliciesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateAgentCloudPoliciesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateAutomatedRestoreMysqldbInstanceReply? CreateAutomatedRestoreMysqldbInstance
        // GraphQL -> createAutomatedRestoreMysqldbInstance: CreateAutomatedRestoreMysqldbInstanceReply! (type)
        public static string CreateAutomatedRestoreMysqldbInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAutomatedRestoreMysqldbInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAutomatedRestoreMysqldbInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateAutomatedRestoreMysqldbInstanceReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? CreateAutomaticAwsTargetMapping
        // GraphQL -> createAutomaticAwsTargetMapping: TargetMapping! (type)
        public static string CreateAutomaticAwsTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAutomaticAwsTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAutomaticAwsTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? CreateAutomaticAzureTargetMapping
        // GraphQL -> createAutomaticAzureTargetMapping: TargetMapping! (type)
        public static string CreateAutomaticAzureTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAutomaticAzureTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAutomaticAzureTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? CreateAutomaticRcsTargetMapping
        // GraphQL -> createAutomaticRcsTargetMapping: TargetMapping! (type)
        public static string CreateAutomaticRcsTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAutomaticRcsTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAutomaticRcsTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CcProvisionJobReply? CreateAwsCluster
        // GraphQL -> createAwsCluster: CcProvisionJobReply! (type)
        public static string CreateAwsCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAwsCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAwsClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CcProvisionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateAwsExocomputeConfigsReply? CreateAwsExocomputeConfigs
        // GraphQL -> createAwsExocomputeConfigs: CreateAwsExocomputeConfigsReply! (type)
        public static string CreateAwsExocomputeConfigs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAwsExocomputeConfigs" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAwsExocomputeConfigsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateAwsExocomputeConfigsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CcProvisionJobReply? CreateAzureCluster
        // GraphQL -> createAzureCluster: CcProvisionJobReply! (type)
        public static string CreateAzureCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createAzureCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAzureClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CcProvisionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateAzureSaasAppAadReply? CreateAzureSaasAppAad
        // GraphQL -> createAzureSaasAppAad: CreateAzureSaasAppAadReply! (type)
        public static string CreateAzureSaasAppAad(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "createAzureSaasAppAad" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateAzureSaasAppAadFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateAzureSaasAppAadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudDirectCopyScheduleReply? CreateCloudDirectCopySchedule
        // GraphQL -> createCloudDirectCopySchedule: CreateCloudDirectCopyScheduleReply! (type)
        public static string CreateCloudDirectCopySchedule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudDirectCopySchedule" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudDirectCopyScheduleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudDirectCopyScheduleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeApplicationReply? CreateCloudNativeApplication
        // GraphQL -> createCloudNativeApplication: CreateCloudNativeApplicationReply! (type)
        public static string CreateCloudNativeApplication(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeApplication" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeApplicationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeApplicationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeAwsStorageSettingReply? CreateCloudNativeAwsStorageSetting
        // GraphQL -> createCloudNativeAwsStorageSetting: CreateCloudNativeAwsStorageSettingReply! (type)
        public static string CreateCloudNativeAwsStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeAwsStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeAwsStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeAwsStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeAzureStorageSettingReply? CreateCloudNativeAzureStorageSetting
        // GraphQL -> createCloudNativeAzureStorageSetting: CreateCloudNativeAzureStorageSettingReply! (type)
        public static string CreateCloudNativeAzureStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeAzureStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeAzureStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeAzureStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeGcpStorageSettingReply? CreateCloudNativeGcpStorageSetting
        // GraphQL -> createCloudNativeGcpStorageSetting: CreateCloudNativeGcpStorageSettingReply! (type)
        public static string CreateCloudNativeGcpStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeGcpStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeGcpStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeGcpStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeLabelRuleReply? CreateCloudNativeLabelRule
        // GraphQL -> createCloudNativeLabelRule: CreateCloudNativeLabelRuleReply! (type)
        public static string CreateCloudNativeLabelRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeLabelRule" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeLabelRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeLabelRuleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeRcvAwsStorageSettingReply? CreateCloudNativeRcvAwsStorageSetting
        // GraphQL -> createCloudNativeRcvAwsStorageSetting: CreateCloudNativeRcvAwsStorageSettingReply! (type)
        public static string CreateCloudNativeRcvAwsStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeRcvAwsStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeRcvAwsStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeRcvAwsStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeRcvAzureStorageSettingReply? CreateCloudNativeRcvAzureStorageSetting
        // GraphQL -> createCloudNativeRcvAzureStorageSetting: CreateCloudNativeRcvAzureStorageSettingReply! (type)
        public static string CreateCloudNativeRcvAzureStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeRcvAzureStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeRcvAzureStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeRcvAzureStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeRcvGcpStorageSettingReply? CreateCloudNativeRcvGcpStorageSetting
        // GraphQL -> createCloudNativeRcvGcpStorageSetting: CreateCloudNativeRcvGcpStorageSettingReply! (type)
        public static string CreateCloudNativeRcvGcpStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeRcvGcpStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeRcvGcpStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeRcvGcpStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCloudNativeTagRuleReply? CreateCloudNativeTagRule
        // GraphQL -> createCloudNativeTagRule: CreateCloudNativeTagRuleReply! (type)
        public static string CreateCloudNativeTagRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCloudNativeTagRule" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCloudNativeTagRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCloudNativeTagRuleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCrossAccountRegOauthPayloadReply? CreateCrossAccountRegOauthPayload
        // GraphQL -> createCrossAccountRegOauthPayload: CreateCrossAccountRegOauthPayloadReply! (type)
        public static string CreateCrossAccountRegOauthPayload(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCrossAccountRegOauthPayload" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCrossAccountRegOauthPayloadFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCrossAccountRegOauthPayloadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> Analyzer? CreateCustomAnalyzer
        // GraphQL -> createCustomAnalyzer: Analyzer! (type)
        public static string CreateCustomAnalyzer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCustomAnalyzer" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCustomAnalyzerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new Analyzer() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateCustomDataTypeReply? CreateCustomDataType
        // GraphQL -> createCustomDataType: CreateCustomDataTypeReply! (type)
        public static string CreateCustomDataType(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createCustomDataType" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateCustomDataTypeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateCustomDataTypeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateDomainControllerSnapshot
        // GraphQL -> createDomainControllerSnapshot: AsyncRequestStatus! (type)
        public static string CreateDomainControllerSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createDomainControllerSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateDomainControllerSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateDownloadSnapshotForVolumeGroup
        // GraphQL -> createDownloadSnapshotForVolumeGroup: AsyncRequestStatus! (type)
        public static string CreateDownloadSnapshotForVolumeGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createDownloadSnapshotForVolumeGroup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateDownloadSnapshotForVolumeGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateExchangeMount
        // GraphQL -> createExchangeMount: AsyncRequestStatus! (type)
        public static string CreateExchangeMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createExchangeMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateExchangeMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateFailoverClusterReply? CreateFailoverCluster
        // GraphQL -> createFailoverCluster: CreateFailoverClusterReply! (type)
        public static string CreateFailoverCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createFailoverCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateFailoverClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateFailoverClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateFailoverClusterAppReply? CreateFailoverClusterApp
        // GraphQL -> createFailoverClusterApp: CreateFailoverClusterAppReply! (type)
        public static string CreateFailoverClusterApp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createFailoverClusterApp" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateFailoverClusterAppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateFailoverClusterAppReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateFilesetSnapshot
        // GraphQL -> createFilesetSnapshot: AsyncRequestStatus! (type)
        public static string CreateFilesetSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createFilesetSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateFilesetSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateFusionComputeMount
        // GraphQL -> createFusionComputeMount: AsyncRequestStatus! (type)
        public static string CreateFusionComputeMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createFusionComputeMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateFusionComputeMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateFusionComputeVmBackup
        // GraphQL -> createFusionComputeVmBackup: AsyncRequestStatus! (type)
        public static string CreateFusionComputeVmBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createFusionComputeVmBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateFusionComputeVmBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GlobalSlaReply? CreateGlobalSla
        // GraphQL -> createGlobalSla: GlobalSlaReply! (type)
        public static string CreateGlobalSla(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createGlobalSla" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateGlobalSlaFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GlobalSlaReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateGuestCredentialReply? CreateGuestCredential
        // GraphQL -> createGuestCredential: CreateGuestCredentialReply! (type)
        public static string CreateGuestCredential(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createGuestCredential" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateGuestCredentialFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateGuestCredentialReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateHypervVirtualMachineSnapshotDiskMount
        // GraphQL -> createHypervVirtualMachineSnapshotDiskMount: AsyncRequestStatus! (type)
        public static string CreateHypervVirtualMachineSnapshotDiskMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createHypervVirtualMachineSnapshotDiskMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateHypervVirtualMachineSnapshotDiskMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateHypervVirtualMachineSnapshotMount
        // GraphQL -> createHypervVirtualMachineSnapshotMount: AsyncRequestStatus! (type)
        public static string CreateHypervVirtualMachineSnapshotMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createHypervVirtualMachineSnapshotMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateHypervVirtualMachineSnapshotMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateIntegrationReply? CreateIntegration
        // GraphQL -> createIntegration: CreateIntegrationReply! (type)
        public static string CreateIntegration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createIntegration" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateIntegrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateIntegrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateIntegrationsReply? CreateIntegrations
        // GraphQL -> createIntegrations: CreateIntegrationsReply! (type)
        public static string CreateIntegrations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createIntegrations" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateIntegrationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateIntegrationsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateK8sAgentManifestReply? CreateK8sAgentManifest
        // GraphQL -> createK8sAgentManifest: CreateK8sAgentManifestReply! (type)
        public static string CreateK8sAgentManifest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createK8sAgentManifest" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateK8sAgentManifestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateK8sAgentManifestReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateK8sClusterReply? CreateK8sCluster
        // GraphQL -> createK8sCluster: CreateK8sClusterReply! (type)
        public static string CreateK8sCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createK8sCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateK8sClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateK8sClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? CreateK8sNamespaceSnapshots
        // GraphQL -> createK8sNamespaceSnapshots: [CreateOnDemandJobReply!]! (type)
        public static string CreateK8sNamespaceSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createK8sNamespaceSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateK8sNamespaceSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateK8sProtectionSetSnapshot
        // GraphQL -> createK8sProtectionSetSnapshot: AsyncRequestStatus! (type)
        public static string CreateK8sProtectionSetSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createK8sProtectionSetSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateK8sProtectionSetSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateLegalHoldReply? CreateLegalHold
        // GraphQL -> createLegalHold: CreateLegalHoldReply! (type)
        public static string CreateLegalHold(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createLegalHold" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateLegalHoldFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateLegalHoldReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? CreateManualTargetMapping
        // GraphQL -> createManualTargetMapping: TargetMapping! (type)
        public static string CreateManualTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createManualTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateManualTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateMssqlLiveMount
        // GraphQL -> createMssqlLiveMount: AsyncRequestStatus! (type)
        public static string CreateMssqlLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createMssqlLiveMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateMssqlLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateMssqlLogShippingConfiguration
        // GraphQL -> createMssqlLogShippingConfiguration: AsyncRequestStatus! (type)
        public static string CreateMssqlLogShippingConfiguration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createMssqlLogShippingConfiguration" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateMssqlLogShippingConfigurationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateNutanixCluster
        // GraphQL -> createNutanixCluster: AsyncRequestStatus! (type)
        public static string CreateNutanixCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createNutanixCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateNutanixClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? CreateNutanixPrismCentral
        // GraphQL -> createNutanixPrismCentral: BatchAsyncRequestStatus! (type)
        public static string CreateNutanixPrismCentral(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createNutanixPrismCentral" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateNutanixPrismCentralFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? CreateO365AppComplete
        // GraphQL -> createO365AppComplete: RequestStatus! (type)
        public static string CreateO365AppComplete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createO365AppComplete" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateO365AppCompleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateO365AppKickoffResp? CreateO365AppKickoff
        // GraphQL -> createO365AppKickoff: CreateO365AppKickoffResp! (type)
        public static string CreateO365AppKickoff(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createO365AppKickoff" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateO365AppKickoffFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateO365AppKickoffResp() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandDb2Backup
        // GraphQL -> createOnDemandDb2Backup: AsyncRequestStatus! (type)
        public static string CreateOnDemandDb2Backup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandDb2Backup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandDb2BackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandExchangeBackup
        // GraphQL -> createOnDemandExchangeBackup: AsyncRequestStatus! (type)
        public static string CreateOnDemandExchangeBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandExchangeBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandExchangeBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandGlueIcebergTableBackupReply? CreateOnDemandGlueIcebergTableBackup
        // GraphQL -> createOnDemandGlueIcebergTableBackup: CreateOnDemandGlueIcebergTableBackupReply! (type)
        public static string CreateOnDemandGlueIcebergTableBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandGlueIcebergTableBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandGlueIcebergTableBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandGlueIcebergTableBackupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandMongoDatabaseBackupV2
        // GraphQL -> createOnDemandMongoDatabaseBackupV2: AsyncRequestStatus! (type)
        public static string CreateOnDemandMongoDatabaseBackupV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandMongoDatabaseBackupV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandMongoDatabaseBackupV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandMssqlBackup
        // GraphQL -> createOnDemandMssqlBackup: AsyncRequestStatus! (type)
        public static string CreateOnDemandMssqlBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandMssqlBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandMssqlBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandMysqldbInstanceSnapshot
        // GraphQL -> createOnDemandMysqldbInstanceSnapshot: AsyncRequestStatus! (type)
        public static string CreateOnDemandMysqldbInstanceSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandMysqldbInstanceSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandMysqldbInstanceSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandNutanixBackup
        // GraphQL -> createOnDemandNutanixBackup: AsyncRequestStatus! (type)
        public static string CreateOnDemandNutanixBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandNutanixBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandNutanixBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandS3TablesIcebergTableBackupReply? CreateOnDemandS3TablesIcebergTableBackup
        // GraphQL -> createOnDemandS3TablesIcebergTableBackup: CreateOnDemandS3TablesIcebergTableBackupReply! (type)
        public static string CreateOnDemandS3TablesIcebergTableBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandS3TablesIcebergTableBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandS3TablesIcebergTableBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandS3TablesIcebergTableBackupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandSapHanaBackup
        // GraphQL -> createOnDemandSapHanaBackup: AsyncRequestStatus! (type)
        public static string CreateOnDemandSapHanaBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandSapHanaBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandSapHanaBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandSapHanaDataBackup
        // GraphQL -> createOnDemandSapHanaDataBackup: AsyncRequestStatus! (type)
        public static string CreateOnDemandSapHanaDataBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandSapHanaDataBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandSapHanaDataBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandSapHanaStorageSnapshot
        // GraphQL -> createOnDemandSapHanaStorageSnapshot: AsyncRequestStatus! (type)
        public static string CreateOnDemandSapHanaStorageSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandSapHanaStorageSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandSapHanaStorageSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOnDemandVolumeGroupBackup
        // GraphQL -> createOnDemandVolumeGroupBackup: AsyncRequestStatus! (type)
        public static string CreateOnDemandVolumeGroupBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOnDemandVolumeGroupBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOnDemandVolumeGroupBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOpsManagerManagedMongoSourceOnDemandSnapshot
        // GraphQL -> createOpsManagerManagedMongoSourceOnDemandSnapshot: AsyncRequestStatus! (type)
        public static string CreateOpsManagerManagedMongoSourceOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOpsManagerManagedMongoSourceOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOpsManagerManagedMongoSourceOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOrGetKmsAzureAppIdReply? CreateOrGetKmsAzureAppId
        // GraphQL -> createOrGetKmsAzureAppId: CreateOrGetKmsAzureAppIdReply! (type)
        public static string CreateOrGetKmsAzureAppId(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "createOrGetKmsAzureAppId" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOrGetKmsAzureAppIdFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOrGetKmsAzureAppIdReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateOraclePdbRestore
        // GraphQL -> createOraclePdbRestore: AsyncRequestStatus! (type)
        public static string CreateOraclePdbRestore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOraclePdbRestore" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOraclePdbRestoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOrgReply? CreateOrg
        // GraphQL -> createOrg: CreateOrgReply! (type)
        public static string CreateOrg(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOrg" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOrgReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOrgSwitchSessionReply? CreateOrgSwitchSession
        // GraphQL -> createOrgSwitchSession: CreateOrgSwitchSessionReply! (type)
        public static string CreateOrgSwitchSession(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createOrgSwitchSession" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateOrgSwitchSessionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOrgSwitchSessionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreatePasskeyReply? CreatePasskey
        // GraphQL -> createPasskey: CreatePasskeyReply! (type)
        public static string CreatePasskey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createPasskey" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreatePasskeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreatePasskeyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreatePolarisReportReply? CreatePolarisReport
        // GraphQL -> createPolarisReport: CreatePolarisReportReply! (type)
        public static string CreatePolarisReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createPolarisReport" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreatePolarisReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreatePolarisReportReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ClassificationPolicyDetail? CreatePolicy
        // GraphQL -> createPolicy: ClassificationPolicyDetail! (type)
        public static string CreatePolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createPolicy" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreatePolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ClassificationPolicyDetail() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreatePureStorageProtectionGroupSnapshot
        // GraphQL -> createPureStorageProtectionGroupSnapshot: AsyncRequestStatus! (type)
        public static string CreatePureStorageProtectionGroupSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createPureStorageProtectionGroupSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreatePureStorageProtectionGroupSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateRcvPrivateEndpointApprovalRequestReply? CreateRcvPrivateEndpointApprovalRequest
        // GraphQL -> createRcvPrivateEndpointApprovalRequest: CreateRcvPrivateEndpointApprovalRequestReply! (type)
        public static string CreateRcvPrivateEndpointApprovalRequest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRcvPrivateEndpointApprovalRequest" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRcvPrivateEndpointApprovalRequestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateRcvPrivateEndpointApprovalRequestReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateRecoveryPlanV2Reply? CreateRecoveryPlanV2
        // GraphQL -> createRecoveryPlanV2: CreateRecoveryPlanV2Reply! (type)
        public static string CreateRecoveryPlanV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRecoveryPlanV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRecoveryPlanV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateRecoveryPlanV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateRecoverySpecsReply? CreateRecoverySpecs
        // GraphQL -> createRecoverySpecs: CreateRecoverySpecsReply! (type)
        public static string CreateRecoverySpecs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRecoverySpecs" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRecoverySpecsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateRecoverySpecsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateRscTagReply? CreateRscTag
        // GraphQL -> createRscTag: CreateRscTagReply! (type)
        public static string CreateRscTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createRscTag" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateRscTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateRscTagReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateS3BucketReply? CreateS3Bucket
        // GraphQL -> createS3Bucket: CreateS3BucketReply! (type)
        public static string CreateS3Bucket(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createS3Bucket" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateS3BucketFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateS3BucketReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? CreateSapHanaSystemRefresh
        // GraphQL -> createSapHanaSystemRefresh: AsyncRequestStatus! (type)
        public static string CreateSapHanaSystemRefresh(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createSapHanaSystemRefresh" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateSapHanaSystemRefreshFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateScheduledReportReply? CreateScheduledReport
        // GraphQL -> createScheduledReport: CreateScheduledReportReply! (type)
        public static string CreateScheduledReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createScheduledReport" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateScheduledReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateScheduledReportReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateSecurityPolicyReply? CreateSecurityPolicy
        // GraphQL -> createSecurityPolicy: CreateSecurityPolicyReply! (type)
        public static string CreateSecurityPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createSecurityPolicy" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateSecurityPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateSecurityPolicyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateServiceAccountReply? CreateServiceAccount
        // GraphQL -> createServiceAccount: CreateServiceAccountReply! (type)
        public static string CreateServiceAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createServiceAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateServiceAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateServiceAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateSsoUsersReply? CreateSsoUsers
        // GraphQL -> createSsoUsers: CreateSsoUsersReply! (type)
        public static string CreateSsoUsers(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createSsoUsers" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateSsoUsersFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateSsoUsersReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateSupportCaseReply? CreateSupportCase
        // GraphQL -> createSupportCase: CreateSupportCaseReply! (type)
        public static string CreateSupportCase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createSupportCase" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateSupportCaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateSupportCaseReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateTprPolicyReply? CreateTprPolicy
        // GraphQL -> createTprPolicy: CreateTprPolicyReply! (type)
        public static string CreateTprPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createTprPolicy" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateTprPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateTprPolicyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateVappSnapshotsReply? CreateVappSnapshots
        // GraphQL -> createVappSnapshots: CreateVappSnapshotsReply! (type)
        public static string CreateVappSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createVappSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateVappSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateVappSnapshotsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateVappsInstantRecoveryReply? CreateVappsInstantRecovery
        // GraphQL -> createVappsInstantRecovery: CreateVappsInstantRecoveryReply! (type)
        public static string CreateVappsInstantRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createVappsInstantRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateVappsInstantRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateVappsInstantRecoveryReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateRemediationMetadata? CreateViolationRemediation
        // GraphQL -> createViolationRemediation: CreateRemediationMetadata! (type)
        public static string CreateViolationRemediation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createViolationRemediation" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateViolationRemediationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateRemediationMetadata() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateVrmReply? CreateVrm
        // GraphQL -> createVrm: CreateVrmReply! (type)
        public static string CreateVrm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createVrm" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateVrmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateVrmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateVsphereAdvancedTagReply? CreateVsphereAdvancedTag
        // GraphQL -> createVsphereAdvancedTag: CreateVsphereAdvancedTagReply! (type)
        public static string CreateVsphereAdvancedTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createVsphereAdvancedTag" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateVsphereAdvancedTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateVsphereAdvancedTagReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateVsphereVcenterReply? CreateVsphereVcenter
        // GraphQL -> createVsphereVcenter: CreateVsphereVcenterReply! (type)
        public static string CreateVsphereVcenter(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createVsphereVcenter" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateVsphereVcenterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateVsphereVcenterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateWebhookV2Reply? CreateWebhookV2
        // GraphQL -> createWebhookV2: CreateWebhookV2Reply! (type)
        public static string CreateWebhookV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "createWebhookV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object CreateWebhookV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateWebhookV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeactivateDataTypeReply? DeactivateDataType
        // GraphQL -> deactivateDataType: DeactivateDataTypeReply! (type)
        public static string DeactivateDataType(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deactivateDataType" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeactivateDataTypeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeactivateDataTypeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeactivateDocumentAttributeReply? DeactivateDocumentAttribute
        // GraphQL -> deactivateDocumentAttribute: DeactivateDocumentAttributeReply! (type)
        public static string DeactivateDocumentAttribute(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deactivateDocumentAttribute" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeactivateDocumentAttributeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeactivateDocumentAttributeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? DeleteAdGroupsFromHierarchy
        // GraphQL -> deleteAdGroupsFromHierarchy: RequestStatus! (type)
        public static string DeleteAdGroupsFromHierarchy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAdGroupsFromHierarchy" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteAdGroupsFromHierarchyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteAgentCloudPoliciesReply? DeleteAgentCloudPolicies
        // GraphQL -> deleteAgentCloudPolicies: DeleteAgentCloudPoliciesReply! (type)
        public static string DeleteAgentCloudPolicies(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAgentCloudPolicies" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteAgentCloudPoliciesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteAgentCloudPoliciesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteAwsExocomputeConfigsReply? DeleteAwsExocomputeConfigs
        // GraphQL -> deleteAwsExocomputeConfigs: DeleteAwsExocomputeConfigsReply! (type)
        public static string DeleteAwsExocomputeConfigs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAwsExocomputeConfigs" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteAwsExocomputeConfigsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteAwsExocomputeConfigsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? DeleteAzureAdDirectory
        // GraphQL -> deleteAzureAdDirectory: CreateOnDemandJobReply! (type)
        public static string DeleteAzureAdDirectory(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAzureAdDirectory" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteAzureAdDirectoryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteAzureCloudAccountReply? DeleteAzureCloudAccount
        // GraphQL -> deleteAzureCloudAccount: DeleteAzureCloudAccountReply! (type)
        public static string DeleteAzureCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAzureCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteAzureCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteAzureCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteAzureCloudAccountExocomputeConfigurationsReply? DeleteAzureCloudAccountExocomputeConfigurations
        // GraphQL -> deleteAzureCloudAccountExocomputeConfigurations: DeleteAzureCloudAccountExocomputeConfigurationsReply! (type)
        public static string DeleteAzureCloudAccountExocomputeConfigurations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAzureCloudAccountExocomputeConfigurations" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteAzureCloudAccountExocomputeConfigurationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteAzureCloudAccountExocomputeConfigurationsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteAzureCloudAccountWithoutOauthReply? DeleteAzureCloudAccountWithoutOauth
        // GraphQL -> deleteAzureCloudAccountWithoutOauth: DeleteAzureCloudAccountWithoutOauthReply! (type)
        public static string DeleteAzureCloudAccountWithoutOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteAzureCloudAccountWithoutOauth" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteAzureCloudAccountWithoutOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteAzureCloudAccountWithoutOauthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteCloudDirectCopyScheduleReply? DeleteCloudDirectCopySchedule
        // GraphQL -> deleteCloudDirectCopySchedule: DeleteCloudDirectCopyScheduleReply! (type)
        public static string DeleteCloudDirectCopySchedule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteCloudDirectCopySchedule" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteCloudDirectCopyScheduleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteCloudDirectCopyScheduleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteClusterMaintenanceStateReply? DeleteClusterMaintenanceState
        // GraphQL -> deleteClusterMaintenanceState: DeleteClusterMaintenanceStateReply! (type)
        public static string DeleteClusterMaintenanceState(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteClusterMaintenanceState" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteClusterMaintenanceStateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteClusterMaintenanceStateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteDb2Database
        // GraphQL -> deleteDb2Database: AsyncRequestStatus! (type)
        public static string DeleteDb2Database(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteDb2Database" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteDb2DatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteDb2Instance
        // GraphQL -> deleteDb2Instance: AsyncRequestStatus! (type)
        public static string DeleteDb2Instance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteDb2Instance" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteDb2InstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteExchangeSnapshotMount
        // GraphQL -> deleteExchangeSnapshotMount: AsyncRequestStatus! (type)
        public static string DeleteExchangeSnapshotMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteExchangeSnapshotMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteExchangeSnapshotMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? DeleteFailoverCluster
        // GraphQL -> deleteFailoverCluster: ResponseSuccess! (type)
        public static string DeleteFailoverCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteFailoverCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteFailoverClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? DeleteFailoverClusterApp
        // GraphQL -> deleteFailoverClusterApp: ResponseSuccess! (type)
        public static string DeleteFailoverClusterApp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteFailoverClusterApp" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteFailoverClusterAppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? DeleteFilesetSnapshots
        // GraphQL -> deleteFilesetSnapshots: ResponseSuccess! (type)
        public static string DeleteFilesetSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteFilesetSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteFilesetSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteFusionComputeMount
        // GraphQL -> deleteFusionComputeMount: AsyncRequestStatus! (type)
        public static string DeleteFusionComputeMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteFusionComputeMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteFusionComputeMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteFusionComputeVrm
        // GraphQL -> deleteFusionComputeVrm: AsyncRequestStatus! (type)
        public static string DeleteFusionComputeVrm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteFusionComputeVrm" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteFusionComputeVrmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteGlobalCertificateReply? DeleteGlobalCertificate
        // GraphQL -> deleteGlobalCertificate: DeleteGlobalCertificateReply! (type)
        public static string DeleteGlobalCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteGlobalCertificate" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteGlobalCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteGlobalCertificateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SlaResult? DeleteGlobalSla
        // GraphQL -> deleteGlobalSla: SlaResult! (type)
        public static string DeleteGlobalSla(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nid: $id\nuserNote: $userNote\n)";
            return "deleteGlobalSla" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteGlobalSlaFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SlaResult() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? DeleteHypervVirtualMachineSnapshot
        // GraphQL -> deleteHypervVirtualMachineSnapshot: RequestSuccess! (type)
        public static string DeleteHypervVirtualMachineSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteHypervVirtualMachineSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteHypervVirtualMachineSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteHypervVirtualMachineSnapshotMount
        // GraphQL -> deleteHypervVirtualMachineSnapshotMount: AsyncRequestStatus! (type)
        public static string DeleteHypervVirtualMachineSnapshotMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteHypervVirtualMachineSnapshotMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteHypervVirtualMachineSnapshotMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteK8sCluster
        // GraphQL -> deleteK8sCluster: AsyncRequestStatus! (type)
        public static string DeleteK8sCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteK8sCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteK8sClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? DeleteK8sProtectionSet
        // GraphQL -> deleteK8sProtectionSet: ResponseSuccess! (type)
        public static string DeleteK8sProtectionSet(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteK8sProtectionSet" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteK8sProtectionSetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteK8sVmMount
        // GraphQL -> deleteK8sVmMount: AsyncRequestStatus! (type)
        public static string DeleteK8sVmMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteK8sVmMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteK8sVmMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteKmipServerReply? DeleteKmipServer
        // GraphQL -> deleteKmipServer: DeleteKmipServerReply! (type)
        public static string DeleteKmipServer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteKmipServer" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteKmipServerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteKmipServerReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteLogShipping
        // GraphQL -> deleteLogShipping: AsyncRequestStatus! (type)
        public static string DeleteLogShipping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteLogShipping" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteLogShippingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteManagedVolumeReply? DeleteManagedVolume
        // GraphQL -> deleteManagedVolume: DeleteManagedVolumeReply! (type)
        public static string DeleteManagedVolume(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteManagedVolume" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteManagedVolumeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteManagedVolumeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteManagedVolumeSnapshotExport
        // GraphQL -> deleteManagedVolumeSnapshotExport: AsyncRequestStatus! (type)
        public static string DeleteManagedVolumeSnapshotExport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteManagedVolumeSnapshotExport" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteManagedVolumeSnapshotExportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteMongoSource
        // GraphQL -> deleteMongoSource: AsyncRequestStatus! (type)
        public static string DeleteMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? DeleteMssqlDbSnapshots
        // GraphQL -> deleteMssqlDbSnapshots: ResponseSuccess! (type)
        public static string DeleteMssqlDbSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteMssqlDbSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteMssqlDbSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteMssqlLiveMount
        // GraphQL -> deleteMssqlLiveMount: AsyncRequestStatus! (type)
        public static string DeleteMssqlLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteMssqlLiveMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteMssqlLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteMysqlInstance
        // GraphQL -> deleteMysqlInstance: AsyncRequestStatus! (type)
        public static string DeleteMysqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteMysqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteMysqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteMysqldbInstanceLiveMount
        // GraphQL -> deleteMysqldbInstanceLiveMount: AsyncRequestStatus! (type)
        public static string DeleteMysqldbInstanceLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteMysqldbInstanceLiveMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteMysqldbInstanceLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteNasSystem
        // GraphQL -> deleteNasSystem: AsyncRequestStatus! (type)
        public static string DeleteNasSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteNasSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteNasSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteNutanixCluster
        // GraphQL -> deleteNutanixCluster: AsyncRequestStatus! (type)
        public static string DeleteNutanixCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteNutanixCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteNutanixClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteNutanixMountV1
        // GraphQL -> deleteNutanixMountV1: AsyncRequestStatus! (type)
        public static string DeleteNutanixMountV1(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteNutanixMountV1" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteNutanixMountV1FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? DeleteNutanixPrismCentral
        // GraphQL -> deleteNutanixPrismCentral: BatchAsyncRequestStatus! (type)
        public static string DeleteNutanixPrismCentral(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteNutanixPrismCentral" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteNutanixPrismCentralFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? DeleteNutanixSnapshot
        // GraphQL -> deleteNutanixSnapshot: RequestSuccess! (type)
        public static string DeleteNutanixSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteNutanixSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteNutanixSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? DeleteNutanixSnapshots
        // GraphQL -> deleteNutanixSnapshots: RequestSuccess! (type)
        public static string DeleteNutanixSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteNutanixSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteNutanixSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? DeleteO365AzureApp
        // GraphQL -> deleteO365AzureApp: RequestStatus! (type)
        public static string DeleteO365AzureApp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\no365AppClientId: $o365AppClientId\no365AppType: $o365AppType\n)";
            return "deleteO365AzureApp" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteO365AzureAppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? DeleteO365Org
        // GraphQL -> deleteO365Org: CreateOnDemandJobReply! (type)
        public static string DeleteO365Org(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\norgId: $orgId\n)";
            return "deleteO365Org" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteO365OrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? DeleteO365ServiceAccount
        // GraphQL -> deleteO365ServiceAccount: RequestStatus! (type)
        public static string DeleteO365ServiceAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\norgId: $orgId\n)";
            return "deleteO365ServiceAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteO365ServiceAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteOracleMount
        // GraphQL -> deleteOracleMount: AsyncRequestStatus! (type)
        public static string DeleteOracleMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteOracleMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteOracleMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeletePasskeyReply? DeletePasskey
        // GraphQL -> deletePasskey: DeletePasskeyReply! (type)
        public static string DeletePasskey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deletePasskey" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeletePasskeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeletePasskeyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeletePostgreSqlDbCluster
        // GraphQL -> deletePostgreSQLDbCluster: AsyncRequestStatus! (type)
        public static string DeletePostgreSqlDbCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deletePostgreSQLDbCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeletePostgreSqlDbClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeletePostgreSqlDbClusterLiveMount
        // GraphQL -> deletePostgreSQLDbClusterLiveMount: AsyncRequestStatus! (type)
        public static string DeletePostgreSqlDbClusterLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deletePostgreSQLDbClusterLiveMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeletePostgreSqlDbClusterLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteRecoveryPlansV2Reply? DeleteRecoveryPlansV2
        // GraphQL -> deleteRecoveryPlansV2: DeleteRecoveryPlansV2Reply! (type)
        public static string DeleteRecoveryPlansV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteRecoveryPlansV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteRecoveryPlansV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteRecoveryPlansV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? DeleteSapHanaDbSnapshot
        // GraphQL -> deleteSapHanaDbSnapshot: ResponseSuccess! (type)
        public static string DeleteSapHanaDbSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSapHanaDbSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteSapHanaDbSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteSapHanaSystem
        // GraphQL -> deleteSapHanaSystem: AsyncRequestStatus! (type)
        public static string DeleteSapHanaSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSapHanaSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteSapHanaSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? DeleteSnapshotsOfUnmanagedObjects
        // GraphQL -> deleteSnapshotsOfUnmanagedObjects: RequestSuccess! (type)
        public static string DeleteSnapshotsOfUnmanagedObjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteSnapshotsOfUnmanagedObjects" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteSnapshotsOfUnmanagedObjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteStorageArraysReply? DeleteStorageArrays
        // GraphQL -> deleteStorageArrays: DeleteStorageArraysReply! (type)
        public static string DeleteStorageArrays(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteStorageArrays" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteStorageArraysFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteStorageArraysReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DeleteTerminatedClusterOperationJobDataReply? DeleteTerminatedClusterOperationJobData
        // GraphQL -> deleteTerminatedClusterOperationJobData: DeleteTerminatedClusterOperationJobDataReply! (type)
        public static string DeleteTerminatedClusterOperationJobData(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteTerminatedClusterOperationJobData" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteTerminatedClusterOperationJobDataFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DeleteTerminatedClusterOperationJobDataReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? DeleteUnmanagedSnapshots
        // GraphQL -> deleteUnmanagedSnapshots: RequestSuccess! (type)
        public static string DeleteUnmanagedSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteUnmanagedSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteUnmanagedSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteVolumeGroupMount
        // GraphQL -> deleteVolumeGroupMount: AsyncRequestStatus! (type)
        public static string DeleteVolumeGroupMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteVolumeGroupMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteVolumeGroupMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? DeleteVsphereAdvancedTag
        // GraphQL -> deleteVsphereAdvancedTag: RequestSuccess! (type)
        public static string DeleteVsphereAdvancedTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteVsphereAdvancedTag" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteVsphereAdvancedTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DeleteVsphereLiveMount
        // GraphQL -> deleteVsphereLiveMount: AsyncRequestStatus! (type)
        public static string DeleteVsphereLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "deleteVsphereLiveMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object DeleteVsphereLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? DisableReplicationPause
        // GraphQL -> disableReplicationPause: ResponseSuccess! (type)
        public static string DisableReplicationPause(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "disableReplicationPause" + args + "\n{\n" + fs + "}\n";
        }
        public static object DisableReplicationPauseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DisableTargetReply? DisableTarget
        // GraphQL -> disableTarget: DisableTargetReply! (type)
        public static string DisableTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "disableTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object DisableTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DisableTargetReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DiscoverDb2Instance
        // GraphQL -> discoverDb2Instance: AsyncRequestStatus! (type)
        public static string DiscoverDb2Instance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "discoverDb2Instance" + args + "\n{\n" + fs + "}\n";
        }
        public static object DiscoverDb2InstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DiscoverMongoSource
        // GraphQL -> discoverMongoSource: AsyncRequestStatus! (type)
        public static string DiscoverMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "discoverMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object DiscoverMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DissolveLegalHoldReply? DissolveLegalHold
        // GraphQL -> dissolveLegalHold: DissolveLegalHoldReply! (type)
        public static string DissolveLegalHold(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "dissolveLegalHold" + args + "\n{\n" + fs + "}\n";
        }
        public static object DissolveLegalHoldFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DissolveLegalHoldReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadActiveDirectorySnapshotFromLocation
        // GraphQL -> downloadActiveDirectorySnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadActiveDirectorySnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadActiveDirectorySnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadActiveDirectorySnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadAnomalyDetailsCsvReply? DownloadAnomalyDetailsCsv
        // GraphQL -> downloadAnomalyDetailsCsv: DownloadAnomalyDetailsCsvReply! (type)
        public static string DownloadAnomalyDetailsCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadAnomalyDetailsCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadAnomalyDetailsCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadAnomalyDetailsCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadCdmTprConfigAsyncReply? DownloadCdmTprConfigurationAsync
        // GraphQL -> downloadCdmTprConfigurationAsync: DownloadCdmTprConfigAsyncReply! (type)
        public static string DownloadCdmTprConfigurationAsync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "downloadCdmTprConfigurationAsync" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadCdmTprConfigurationAsyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadCdmTprConfigAsyncReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadDb2Snapshot
        // GraphQL -> downloadDb2Snapshot: AsyncRequestStatus! (type)
        public static string DownloadDb2Snapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadDb2Snapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadDb2SnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadDb2SnapshotV2
        // GraphQL -> downloadDb2SnapshotV2: AsyncRequestStatus! (type)
        public static string DownloadDb2SnapshotV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadDb2SnapshotV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadDb2SnapshotV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadDb2SnapshotsForPointInTimeRecovery
        // GraphQL -> downloadDb2SnapshotsForPointInTimeRecovery: AsyncRequestStatus! (type)
        public static string DownloadDb2SnapshotsForPointInTimeRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadDb2SnapshotsForPointInTimeRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadDb2SnapshotsForPointInTimeRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadExchangeSnapshot
        // GraphQL -> downloadExchangeSnapshot: AsyncRequestStatus! (type)
        public static string DownloadExchangeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadExchangeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadExchangeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadExchangeSnapshotV2
        // GraphQL -> downloadExchangeSnapshotV2: AsyncRequestStatus! (type)
        public static string DownloadExchangeSnapshotV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadExchangeSnapshotV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadExchangeSnapshotV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncDownloadReply? DownloadFile
        // GraphQL -> downloadFile: AsyncDownloadReply! (type)
        public static string DownloadFile(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFile" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFileFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncDownloadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFilesFromFusionComputeSnapshot
        // GraphQL -> downloadFilesFromFusionComputeSnapshot: AsyncRequestStatus! (type)
        public static string DownloadFilesFromFusionComputeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFilesFromFusionComputeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFilesFromFusionComputeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFilesManagedVolumeSnapshotFromArchivalLocation
        // GraphQL -> downloadFilesManagedVolumeSnapshotFromArchivalLocation: AsyncRequestStatus! (type)
        public static string DownloadFilesManagedVolumeSnapshotFromArchivalLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFilesManagedVolumeSnapshotFromArchivalLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFilesManagedVolumeSnapshotFromArchivalLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFilesNutanixSnapshot
        // GraphQL -> downloadFilesNutanixSnapshot: AsyncRequestStatus! (type)
        public static string DownloadFilesNutanixSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFilesNutanixSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFilesNutanixSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFilesNutanixSnapshotFromArchivalLocation
        // GraphQL -> downloadFilesNutanixSnapshotFromArchivalLocation: AsyncRequestStatus! (type)
        public static string DownloadFilesNutanixSnapshotFromArchivalLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFilesNutanixSnapshotFromArchivalLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFilesNutanixSnapshotFromArchivalLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFilesetSnapshot
        // GraphQL -> downloadFilesetSnapshot: AsyncRequestStatus! (type)
        public static string DownloadFilesetSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFilesetSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFilesetSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFilesetSnapshotFromLocation
        // GraphQL -> downloadFilesetSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadFilesetSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFilesetSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFilesetSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFromArchiveV2
        // GraphQL -> downloadFromArchiveV2: AsyncRequestStatus! (type)
        public static string DownloadFromArchiveV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFromArchiveV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFromArchiveV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadFusionComputeSnapshotFromLocation
        // GraphQL -> downloadFusionComputeSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadFusionComputeSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadFusionComputeSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadFusionComputeSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadHypervSnapshotFromLocation
        // GraphQL -> downloadHypervSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadHypervSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadHypervSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadHypervSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadHypervVirtualMachineLevelFiles
        // GraphQL -> downloadHypervVirtualMachineLevelFiles: AsyncRequestStatus! (type)
        public static string DownloadHypervVirtualMachineLevelFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadHypervVirtualMachineLevelFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadHypervVirtualMachineLevelFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadHypervVirtualMachineSnapshot
        // GraphQL -> downloadHypervVirtualMachineSnapshot: AsyncRequestStatus! (type)
        public static string DownloadHypervVirtualMachineSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadHypervVirtualMachineSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadHypervVirtualMachineSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadHypervVirtualMachineSnapshotFiles
        // GraphQL -> downloadHypervVirtualMachineSnapshotFiles: AsyncRequestStatus! (type)
        public static string DownloadHypervVirtualMachineSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadHypervVirtualMachineSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadHypervVirtualMachineSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadK8sProtectionSetSnapshotFiles
        // GraphQL -> downloadK8sProtectionSetSnapshotFiles: AsyncRequestStatus! (type)
        public static string DownloadK8sProtectionSetSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadK8sProtectionSetSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadK8sProtectionSetSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadK8sSnapshotFromLocation
        // GraphQL -> downloadK8sSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadK8sSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadK8sSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadK8sSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadManagedVolumeFiles
        // GraphQL -> downloadManagedVolumeFiles: AsyncRequestStatus! (type)
        public static string DownloadManagedVolumeFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadManagedVolumeFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadManagedVolumeFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadManagedVolumeFromLocation
        // GraphQL -> downloadManagedVolumeFromLocation: AsyncRequestStatus! (type)
        public static string DownloadManagedVolumeFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadManagedVolumeFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadManagedVolumeFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadMongoCollectionSetSnapshotsForPointInTimeRecovery
        // GraphQL -> downloadMongoCollectionSetSnapshotsForPointInTimeRecovery: AsyncRequestStatus! (type)
        public static string DownloadMongoCollectionSetSnapshotsForPointInTimeRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadMongoCollectionSetSnapshotsForPointInTimeRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadMongoCollectionSetSnapshotsForPointInTimeRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadMongoOpsManagerSourceSnapshotsForPointInTimeRecovery
        // GraphQL -> downloadMongoOpsManagerSourceSnapshotsForPointInTimeRecovery: AsyncRequestStatus! (type)
        public static string DownloadMongoOpsManagerSourceSnapshotsForPointInTimeRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadMongoOpsManagerSourceSnapshotsForPointInTimeRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadMongoOpsManagerSourceSnapshotsForPointInTimeRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadMssqlDatabaseBackupFiles
        // GraphQL -> downloadMssqlDatabaseBackupFiles: AsyncRequestStatus! (type)
        public static string DownloadMssqlDatabaseBackupFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadMssqlDatabaseBackupFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadMssqlDatabaseBackupFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadMssqlDatabaseFilesFromArchivalLocation
        // GraphQL -> downloadMssqlDatabaseFilesFromArchivalLocation: AsyncRequestStatus! (type)
        public static string DownloadMssqlDatabaseFilesFromArchivalLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadMssqlDatabaseFilesFromArchivalLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadMssqlDatabaseFilesFromArchivalLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadNutanixSnapshot
        // GraphQL -> downloadNutanixSnapshot: AsyncRequestStatus! (type)
        public static string DownloadNutanixSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadNutanixSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadNutanixSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadNutanixVdisks
        // GraphQL -> downloadNutanixVdisks: AsyncRequestStatus! (type)
        public static string DownloadNutanixVdisks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadNutanixVdisks" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadNutanixVdisksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadNutanixVmFromLocation
        // GraphQL -> downloadNutanixVmFromLocation: AsyncRequestStatus! (type)
        public static string DownloadNutanixVmFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadNutanixVmFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadNutanixVmFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadCsvReply? DownloadObjectFilesCsv
        // GraphQL -> downloadObjectFilesCsv: DownloadCsvReply! (type)
        public static string DownloadObjectFilesCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadObjectFilesCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadObjectFilesCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadCsvReply? DownloadObjectsListCsv
        // GraphQL -> downloadObjectsListCsv: DownloadCsvReply! (type)
        public static string DownloadObjectsListCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadObjectsListCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadObjectsListCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadOpenstackSnapshotFromLocation
        // GraphQL -> downloadOpenstackSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadOpenstackSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadOpenstackSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadOpenstackSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadOracleDatabaseSnapshot
        // GraphQL -> downloadOracleDatabaseSnapshot: AsyncRequestStatus! (type)
        public static string DownloadOracleDatabaseSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadOracleDatabaseSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadOracleDatabaseSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadOracleSnapshotFromLocation
        // GraphQL -> downloadOracleSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadOracleSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadOracleSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadOracleSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadOracleSnapshotFromLocationV2
        // GraphQL -> downloadOracleSnapshotFromLocationV2: AsyncRequestStatus! (type)
        public static string DownloadOracleSnapshotFromLocationV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadOracleSnapshotFromLocationV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadOracleSnapshotFromLocationV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadPureStorageProtectionGroupSnapshotFromLocation
        // GraphQL -> downloadPureStorageProtectionGroupSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadPureStorageProtectionGroupSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadPureStorageProtectionGroupSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadPureStorageProtectionGroupSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncDownloadReply? DownloadReportCsvAsync
        // GraphQL -> downloadReportCsvAsync: AsyncDownloadReply! (type)
        public static string DownloadReportCsvAsync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadReportCsvAsync" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadReportCsvAsyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncDownloadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncDownloadReply? DownloadReportPdfAsync
        // GraphQL -> downloadReportPdfAsync: AsyncDownloadReply! (type)
        public static string DownloadReportPdfAsync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadReportPdfAsync" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadReportPdfAsyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncDownloadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadResultsCsvReply? DownloadResultsCsv
        // GraphQL -> downloadResultsCsv: DownloadResultsCsvReply! (type)
        public static string DownloadResultsCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ncrawlId: $crawlId\ndownloadFilter: $downloadFilter\n)";
            return "downloadResultsCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadResultsCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadResultsCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadSalesforceArchivedRecordsReply? DownloadSalesforceArchivedRecords
        // GraphQL -> downloadSalesforceArchivedRecords: DownloadSalesforceArchivedRecordsReply! (type)
        public static string DownloadSalesforceArchivedRecords(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadSalesforceArchivedRecords" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadSalesforceArchivedRecordsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadSalesforceArchivedRecordsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadSalesforcePermissionsReply? DownloadSalesforcePermissions
        // GraphQL -> downloadSalesforcePermissions: DownloadSalesforcePermissionsReply! (type)
        public static string DownloadSalesforcePermissions(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadSalesforcePermissions" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadSalesforcePermissionsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadSalesforcePermissionsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadSapHanaSnapshot
        // GraphQL -> downloadSapHanaSnapshot: AsyncRequestStatus! (type)
        public static string DownloadSapHanaSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadSapHanaSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadSapHanaSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadSapHanaSnapshotFromLocation
        // GraphQL -> downloadSapHanaSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadSapHanaSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadSapHanaSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadSapHanaSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadSapHanaSnapshotsForPointInTimeRecovery
        // GraphQL -> downloadSapHanaSnapshotsForPointInTimeRecovery: AsyncRequestStatus! (type)
        public static string DownloadSapHanaSnapshotsForPointInTimeRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadSapHanaSnapshotsForPointInTimeRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadSapHanaSnapshotsForPointInTimeRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadCsvReply? DownloadSnapshotResultsCsv
        // GraphQL -> downloadSnapshotResultsCsv: DownloadCsvReply! (type)
        public static string DownloadSnapshotResultsCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nsnappableFid: $snappableFid\nsnapshotFid: $snapshotFid\ndownloadFilter: $downloadFilter\n)";
            return "downloadSnapshotResultsCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadSnapshotResultsCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadThreatHuntCsvReply? DownloadThreatHuntCsv
        // GraphQL -> downloadThreatHuntCsv: DownloadThreatHuntCsvReply! (type)
        public static string DownloadThreatHuntCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadThreatHuntCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadThreatHuntCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadThreatHuntCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadThreatHuntV2CsvResponse? DownloadThreatHuntV2ResultsCsv
        // GraphQL -> downloadThreatHuntV2ResultsCsv: DownloadThreatHuntV2CsvResponse! (type)
        public static string DownloadThreatHuntV2ResultsCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadThreatHuntV2ResultsCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadThreatHuntV2ResultsCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadThreatHuntV2CsvResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadCsvReply? DownloadUserActivityCsv
        // GraphQL -> downloadUserActivityCsv: DownloadCsvReply! (type)
        public static string DownloadUserActivityCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadUserActivityCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadUserActivityCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadCsvReply? DownloadUserFileActivityCsv
        // GraphQL -> downloadUserFileActivityCsv: DownloadCsvReply! (type)
        public static string DownloadUserFileActivityCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadUserFileActivityCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadUserFileActivityCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadVolumeGroupSnapshotFiles
        // GraphQL -> downloadVolumeGroupSnapshotFiles: AsyncRequestStatus! (type)
        public static string DownloadVolumeGroupSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadVolumeGroupSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadVolumeGroupSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadVolumeGroupSnapshotFromLocation
        // GraphQL -> downloadVolumeGroupSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string DownloadVolumeGroupSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadVolumeGroupSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadVolumeGroupSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? DownloadVsphereVirtualMachineFiles
        // GraphQL -> downloadVsphereVirtualMachineFiles: AsyncRequestStatus! (type)
        public static string DownloadVsphereVirtualMachineFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "downloadVsphereVirtualMachineFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object DownloadVsphereVirtualMachineFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> EditPasskeyReply? EditPasskey
        // GraphQL -> editPasskey: EditPasskeyReply! (type)
        public static string EditPasskey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "editPasskey" + args + "\n{\n" + fs + "}\n";
        }
        public static object EditPasskeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new EditPasskeyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> EnableAutomaticFmdUploadReply? EnableAutomaticFmdUpload
        // GraphQL -> enableAutomaticFmdUpload: EnableAutomaticFmdUploadReply! (type)
        public static string EnableAutomaticFmdUpload(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableAutomaticFmdUpload" + args + "\n{\n" + fs + "}\n";
        }
        public static object EnableAutomaticFmdUploadFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new EnableAutomaticFmdUploadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> EnableDisableAppConsistencyReply? EnableDisableAppConsistency
        // GraphQL -> enableDisableAppConsistency: EnableDisableAppConsistencyReply! (type)
        public static string EnableDisableAppConsistency(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableDisableAppConsistency" + args + "\n{\n" + fs + "}\n";
        }
        public static object EnableDisableAppConsistencyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new EnableDisableAppConsistencyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? EnableO365SharePoint
        // GraphQL -> enableO365SharePoint: RequestStatus! (type)
        public static string EnableO365SharePoint(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableO365SharePoint" + args + "\n{\n" + fs + "}\n";
        }
        public static object EnableO365SharePointFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? EnableO365Teams
        // GraphQL -> enableO365Teams: RequestStatus! (type)
        public static string EnableO365Teams(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nexocomputeClusterId: $exocomputeClusterId\n)";
            return "enableO365Teams" + args + "\n{\n" + fs + "}\n";
        }
        public static object EnableO365TeamsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? EnableReplicationPause
        // GraphQL -> enableReplicationPause: ResponseSuccess! (type)
        public static string EnableReplicationPause(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableReplicationPause" + args + "\n{\n" + fs + "}\n";
        }
        public static object EnableReplicationPauseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> EnableTargetReply? EnableTarget
        // GraphQL -> enableTarget: EnableTargetReply! (type)
        public static string EnableTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enableTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object EnableTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new EnableTargetReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> EndManagedVolumeSnapshotReply? EndManagedVolumeSnapshot
        // GraphQL -> endManagedVolumeSnapshot: EndManagedVolumeSnapshotReply! (type)
        public static string EndManagedVolumeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "endManagedVolumeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object EndManagedVolumeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new EndManagedVolumeSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> EnterNodeMaintenanceModeReply? EnterNodeMaintenanceMode
        // GraphQL -> enterNodeMaintenanceMode: EnterNodeMaintenanceModeReply! (type)
        public static string EnterNodeMaintenanceMode(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "enterNodeMaintenanceMode" + args + "\n{\n" + fs + "}\n";
        }
        public static object EnterNodeMaintenanceModeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new EnterNodeMaintenanceModeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> EscalateSupportCaseWithCommentReply? EscalateSupportCaseWithComment
        // GraphQL -> escalateSupportCaseWithComment: EscalateSupportCaseWithCommentReply! (type)
        public static string EscalateSupportCaseWithComment(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "escalateSupportCaseWithComment" + args + "\n{\n" + fs + "}\n";
        }
        public static object EscalateSupportCaseWithCommentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new EscalateSupportCaseWithCommentReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? ExcludeVmDisks
        // GraphQL -> excludeVmDisks: RequestSuccess! (type)
        public static string ExcludeVmDisks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "excludeVmDisks" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExcludeVmDisksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ExitNodeMaintenanceModeReply? ExitNodeMaintenanceMode
        // GraphQL -> exitNodeMaintenanceMode: ExitNodeMaintenanceModeReply! (type)
        public static string ExitNodeMaintenanceMode(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exitNodeMaintenanceMode" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExitNodeMaintenanceModeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ExitNodeMaintenanceModeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ExocomputeClusterConnectReply? ExocomputeClusterConnect
        // GraphQL -> exocomputeClusterConnect: ExocomputeClusterConnectReply! (type)
        public static string ExocomputeClusterConnect(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exocomputeClusterConnect" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExocomputeClusterConnectFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ExocomputeClusterConnectReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExpireDownloadedDb2Snapshots
        // GraphQL -> expireDownloadedDb2Snapshots: AsyncRequestStatus! (type)
        public static string ExpireDownloadedDb2Snapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "expireDownloadedDb2Snapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExpireDownloadedDb2SnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExpireDownloadedSapHanaSnapshots
        // GraphQL -> expireDownloadedSapHanaSnapshots: AsyncRequestStatus! (type)
        public static string ExpireDownloadedSapHanaSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "expireDownloadedSapHanaSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExpireDownloadedSapHanaSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExpireMongoCollectionSetDownloadedSnapshots
        // GraphQL -> expireMongoCollectionSetDownloadedSnapshots: AsyncRequestStatus! (type)
        public static string ExpireMongoCollectionSetDownloadedSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "expireMongoCollectionSetDownloadedSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExpireMongoCollectionSetDownloadedSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExpireMongoOpsManagerSourceDownloadedSnapshots
        // GraphQL -> expireMongoOpsManagerSourceDownloadedSnapshots: AsyncRequestStatus! (type)
        public static string ExpireMongoOpsManagerSourceDownloadedSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "expireMongoOpsManagerSourceDownloadedSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExpireMongoOpsManagerSourceDownloadedSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ExpireSnoozedDirectoriesReply? ExpireSnoozedDirectories
        // GraphQL -> expireSnoozedDirectories: ExpireSnoozedDirectoriesReply! (type)
        public static string ExpireSnoozedDirectories(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "expireSnoozedDirectories" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExpireSnoozedDirectoriesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ExpireSnoozedDirectoriesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportExchangeDatabase
        // GraphQL -> exportExchangeDatabase: AsyncRequestStatus! (type)
        public static string ExportExchangeDatabase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportExchangeDatabase" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportExchangeDatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportFusionComputeSnapshot
        // GraphQL -> exportFusionComputeSnapshot: AsyncRequestStatus! (type)
        public static string ExportFusionComputeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportFusionComputeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportFusionComputeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportHypervVirtualMachine
        // GraphQL -> exportHypervVirtualMachine: AsyncRequestStatus! (type)
        public static string ExportHypervVirtualMachine(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportHypervVirtualMachine" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportHypervVirtualMachineFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? ExportK8sNamespace
        // GraphQL -> exportK8sNamespace: CreateOnDemandJobReply! (type)
        public static string ExportK8sNamespace(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportK8sNamespace" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportK8sNamespaceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportK8sProtectionSetSnapshot
        // GraphQL -> exportK8sProtectionSetSnapshot: AsyncRequestStatus! (type)
        public static string ExportK8sProtectionSetSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportK8sProtectionSetSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportK8sProtectionSetSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportK8sVirtualMachineSnapshot
        // GraphQL -> exportK8sVirtualMachineSnapshot: AsyncRequestStatus! (type)
        public static string ExportK8sVirtualMachineSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportK8sVirtualMachineSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportK8sVirtualMachineSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportManagedVolumeSnapshot
        // GraphQL -> exportManagedVolumeSnapshot: AsyncRequestStatus! (type)
        public static string ExportManagedVolumeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportManagedVolumeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportManagedVolumeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportMssqlDatabase
        // GraphQL -> exportMssqlDatabase: AsyncRequestStatus! (type)
        public static string ExportMssqlDatabase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportMssqlDatabase" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportMssqlDatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportNutanixSnapshot
        // GraphQL -> exportNutanixSnapshot: AsyncRequestStatus! (type)
        public static string ExportNutanixSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportNutanixSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportNutanixSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? ExportO365Mailbox
        // GraphQL -> exportO365Mailbox: CreateOnDemandJobReply! (type)
        public static string ExportO365Mailbox(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nexportConfig: $exportConfig\n)";
            return "exportO365Mailbox" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportO365MailboxFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? ExportO365MailboxV2
        // GraphQL -> exportO365MailboxV2: [CreateOnDemandJobReply!]! (type)
        public static string ExportO365MailboxV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportO365MailboxV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportO365MailboxV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportOracleDatabase
        // GraphQL -> exportOracleDatabase: AsyncRequestStatus! (type)
        public static string ExportOracleDatabase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportOracleDatabase" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportOracleDatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportOracleTablespace
        // GraphQL -> exportOracleTablespace: AsyncRequestStatus! (type)
        public static string ExportOracleTablespace(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportOracleTablespace" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportOracleTablespaceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ExportPermissionsReply? ExportPermissions
        // GraphQL -> exportPermissions: ExportPermissionsReply! (type)
        public static string ExportPermissions(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportPermissions" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportPermissionsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ExportPermissionsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ExportPolicyViolationsCsvReply? ExportPolicyViolationsCsv
        // GraphQL -> exportPolicyViolationsCsv: ExportPolicyViolationsCsvReply! (type)
        public static string ExportPolicyViolationsCsv(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportPolicyViolationsCsv" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportPolicyViolationsCsvFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ExportPolicyViolationsCsvReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ExportPrincipalSummaryResp? ExportPrincipalsSummary
        // GraphQL -> exportPrincipalsSummary: ExportPrincipalSummaryResp! (type)
        public static string ExportPrincipalsSummary(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nfilter: $filter\ntimelineDate: $timelineDate\nhistoricalDeltaDays: $historicalDeltaDays\n)";
            return "exportPrincipalsSummary" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportPrincipalsSummaryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ExportPrincipalSummaryResp() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportProxmoxVmSnapshot
        // GraphQL -> exportProxmoxVmSnapshot: AsyncRequestStatus! (type)
        public static string ExportProxmoxVmSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportProxmoxVmSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportProxmoxVmSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportPureStorageProtectionGroupSnapshot
        // GraphQL -> exportPureStorageProtectionGroupSnapshot: AsyncRequestStatus! (type)
        public static string ExportPureStorageProtectionGroupSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportPureStorageProtectionGroupSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportPureStorageProtectionGroupSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ExportSlaManagedVolumeSnapshot
        // GraphQL -> exportSlaManagedVolumeSnapshot: AsyncRequestStatus! (type)
        public static string ExportSlaManagedVolumeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "exportSlaManagedVolumeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object ExportSlaManagedVolumeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? FailoverHaPolicy
        // GraphQL -> failoverHaPolicy: AsyncRequestStatus! (type)
        public static string FailoverHaPolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "failoverHaPolicy" + args + "\n{\n" + fs + "}\n";
        }
        public static object FailoverHaPolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? FilesetDownloadSnapshotFiles
        // GraphQL -> filesetDownloadSnapshotFiles: AsyncRequestStatus! (type)
        public static string FilesetDownloadSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "filesetDownloadSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object FilesetDownloadSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? FilesetDownloadSnapshotFilesFromArchivalLocation
        // GraphQL -> filesetDownloadSnapshotFilesFromArchivalLocation: AsyncRequestStatus! (type)
        public static string FilesetDownloadSnapshotFilesFromArchivalLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "filesetDownloadSnapshotFilesFromArchivalLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object FilesetDownloadSnapshotFilesFromArchivalLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? FilesetExportSnapshotFiles
        // GraphQL -> filesetExportSnapshotFiles: AsyncRequestStatus! (type)
        public static string FilesetExportSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "filesetExportSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object FilesetExportSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? FilesetExportSnapshotFilesFromArchivalLocation
        // GraphQL -> filesetExportSnapshotFilesFromArchivalLocation: AsyncRequestStatus! (type)
        public static string FilesetExportSnapshotFilesFromArchivalLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "filesetExportSnapshotFilesFromArchivalLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object FilesetExportSnapshotFilesFromArchivalLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? FilesetRecoverFiles
        // GraphQL -> filesetRecoverFiles: AsyncRequestStatus! (type)
        public static string FilesetRecoverFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "filesetRecoverFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object FilesetRecoverFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? FilesetRecoverFilesFromArchivalLocation
        // GraphQL -> filesetRecoverFilesFromArchivalLocation: AsyncRequestStatus! (type)
        public static string FilesetRecoverFilesFromArchivalLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "filesetRecoverFilesFromArchivalLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object FilesetRecoverFilesFromArchivalLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> FinalizeAwsCloudAccountDeletionReply? FinalizeAwsCloudAccountDeletion
        // GraphQL -> finalizeAwsCloudAccountDeletion: FinalizeAwsCloudAccountDeletionReply! (type)
        public static string FinalizeAwsCloudAccountDeletion(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "finalizeAwsCloudAccountDeletion" + args + "\n{\n" + fs + "}\n";
        }
        public static object FinalizeAwsCloudAccountDeletionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new FinalizeAwsCloudAccountDeletionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> FinalizeAwsCloudAccountProtectionReply? FinalizeAwsCloudAccountProtection
        // GraphQL -> finalizeAwsCloudAccountProtection: FinalizeAwsCloudAccountProtectionReply! (type)
        public static string FinalizeAwsCloudAccountProtection(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "finalizeAwsCloudAccountProtection" + args + "\n{\n" + fs + "}\n";
        }
        public static object FinalizeAwsCloudAccountProtectionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new FinalizeAwsCloudAccountProtectionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> FinishArchivalMigrationReply? FinishArchivalMigration
        // GraphQL -> finishArchivalMigration: FinishArchivalMigrationReply! (type)
        public static string FinishArchivalMigration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "finishArchivalMigration" + args + "\n{\n" + fs + "}\n";
        }
        public static object FinishArchivalMigrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new FinishArchivalMigrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? ForceDeleteCloudAccount
        // GraphQL -> forceDeleteCloudAccount: AsyncJobStatus! (type)
        public static string ForceDeleteCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "forceDeleteCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object ForceDeleteCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GcpCloudAccountAddProjectsReply? GcpCloudAccountAddProjects
        // GraphQL -> gcpCloudAccountAddProjects: GcpCloudAccountAddProjectsReply! (type)
        public static string GcpCloudAccountAddProjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpCloudAccountAddProjects" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpCloudAccountAddProjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GcpCloudAccountAddProjectsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? GcpCloudAccountDeleteProjectsV2
        // GraphQL -> gcpCloudAccountDeleteProjectsV2: BatchAsyncJobStatus! (type)
        public static string GcpCloudAccountDeleteProjectsV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpCloudAccountDeleteProjectsV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpCloudAccountDeleteProjectsV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GcpCloudAccountOauthCompleteReply? GcpCloudAccountOauthComplete
        // GraphQL -> gcpCloudAccountOauthComplete: GcpCloudAccountOauthCompleteReply! (type)
        public static string GcpCloudAccountOauthComplete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpCloudAccountOauthComplete" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpCloudAccountOauthCompleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GcpCloudAccountOauthCompleteReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GcpCloudAccountOauthInitiateReply? GcpCloudAccountOauthInitiate
        // GraphQL -> gcpCloudAccountOauthInitiate: GcpCloudAccountOauthInitiateReply! (type)
        public static string GcpCloudAccountOauthInitiate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpCloudAccountOauthInitiate" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpCloudAccountOauthInitiateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GcpCloudAccountOauthInitiateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GcpCloudAccountUpgradeProjectsReply? GcpCloudAccountUpgradeProjects
        // GraphQL -> gcpCloudAccountUpgradeProjects: GcpCloudAccountUpgradeProjectsReply! (type)
        public static string GcpCloudAccountUpgradeProjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpCloudAccountUpgradeProjects" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpCloudAccountUpgradeProjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GcpCloudAccountUpgradeProjectsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? GcpNativeExportBigQueryDataset
        // GraphQL -> gcpNativeExportBigQueryDataset: AsyncJobStatus! (type)
        public static string GcpNativeExportBigQueryDataset(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeExportBigQueryDataset" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeExportBigQueryDatasetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? GcpNativeExportCloudSqlInstance
        // GraphQL -> gcpNativeExportCloudSqlInstance: AsyncJobStatus! (type)
        public static string GcpNativeExportCloudSqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeExportCloudSqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeExportCloudSqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? GcpNativeExportDisk
        // GraphQL -> gcpNativeExportDisk: AsyncJobStatus! (type)
        public static string GcpNativeExportDisk(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeExportDisk" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeExportDiskFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? GcpNativeExportGceInstance
        // GraphQL -> gcpNativeExportGceInstance: AsyncJobStatus! (type)
        public static string GcpNativeExportGceInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeExportGceInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeExportGceInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? GcpNativeRefreshProjects
        // GraphQL -> gcpNativeRefreshProjects: BatchAsyncJobStatus! (type)
        public static string GcpNativeRefreshProjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeRefreshProjects" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeRefreshProjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? GcpNativeRestoreBigQueryDataset
        // GraphQL -> gcpNativeRestoreBigQueryDataset: AsyncJobStatus! (type)
        public static string GcpNativeRestoreBigQueryDataset(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeRestoreBigQueryDataset" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeRestoreBigQueryDatasetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? GcpNativeRestoreCloudSqlInstance
        // GraphQL -> gcpNativeRestoreCloudSqlInstance: AsyncJobStatus! (type)
        public static string GcpNativeRestoreCloudSqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeRestoreCloudSqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeRestoreCloudSqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? GcpNativeRestoreGceInstance
        // GraphQL -> gcpNativeRestoreGceInstance: AsyncJobStatus! (type)
        public static string GcpNativeRestoreGceInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "gcpNativeRestoreGceInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object GcpNativeRestoreGceInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GenerateCdmTotpSecretReply? GenerateCdmTotpSecret
        // GraphQL -> generateCdmTotpSecret: GenerateCdmTotpSecretReply! (type)
        public static string GenerateCdmTotpSecret(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateCdmTotpSecret" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateCdmTotpSecretFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GenerateCdmTotpSecretReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ClusterRegistrationToken? GenerateClusterRegistrationToken
        // GraphQL -> generateClusterRegistrationToken: ClusterRegistrationToken! (type)
        public static string GenerateClusterRegistrationToken(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateClusterRegistrationToken" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateClusterRegistrationTokenFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ClusterRegistrationToken() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GenerateConfigProtectionRestoreFormReply? GenerateConfigProtectionRestoreForm
        // GraphQL -> generateConfigProtectionRestoreForm: GenerateConfigProtectionRestoreFormReply! (type)
        public static string GenerateConfigProtectionRestoreForm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateConfigProtectionRestoreForm" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateConfigProtectionRestoreFormFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GenerateConfigProtectionRestoreFormReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> Csr? GenerateCsr
        // GraphQL -> generateCsr: Csr! (type)
        public static string GenerateCsr(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nname: $name\nhostnames: $hostnames\norganization: $organization\norganizationUnit: $organizationUnit\ncountry: $country\nstate: $state\ncity: $city\nemail: $email\nsurname: $surname\nuserId: $userId\nkeyGenerationParams: $keyGenerationParams\n)";
            return "generateCsr" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateCsrFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new Csr() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GenerateEdgeRegistrationCodesReply? GenerateEdgeRegistrationCodes
        // GraphQL -> generateEdgeRegistrationCodes: GenerateEdgeRegistrationCodesReply! (type)
        public static string GenerateEdgeRegistrationCodes(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateEdgeRegistrationCodes" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateEdgeRegistrationCodesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GenerateEdgeRegistrationCodesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? GenerateFilesetBackupReport
        // GraphQL -> generateFilesetBackupReport: AsyncRequestStatus! (type)
        public static string GenerateFilesetBackupReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateFilesetBackupReport" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateFilesetBackupReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> K8sManifestResponse? GenerateK8sManifest
        // GraphQL -> generateK8sManifest: K8sManifestResponse! (type)
        public static string GenerateK8sManifest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateK8sManifest" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateK8sManifestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new K8sManifestResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GeneratePresignedUrlForDownloadReply? GeneratePresignedUrlForDownload
        // GraphQL -> generatePresignedUrlForDownload: GeneratePresignedUrlForDownloadReply! (type)
        public static string GeneratePresignedUrlForDownload(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generatePresignedUrlForDownload" + args + "\n{\n" + fs + "}\n";
        }
        public static object GeneratePresignedUrlForDownloadFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GeneratePresignedUrlForDownloadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GeneratePresignedUrlForPartUploadReply? GeneratePresignedUrlForPartUpload
        // GraphQL -> generatePresignedUrlForPartUpload: GeneratePresignedUrlForPartUploadReply! (type)
        public static string GeneratePresignedUrlForPartUpload(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generatePresignedUrlForPartUpload" + args + "\n{\n" + fs + "}\n";
        }
        public static object GeneratePresignedUrlForPartUploadFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GeneratePresignedUrlForPartUploadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GeneratePreviewMessageForWebhookTemplateReply? GeneratePreviewMessageForWebhookTemplate
        // GraphQL -> generatePreviewMessageForWebhookTemplate: GeneratePreviewMessageForWebhookTemplateReply! (type)
        public static string GeneratePreviewMessageForWebhookTemplate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generatePreviewMessageForWebhookTemplate" + args + "\n{\n" + fs + "}\n";
        }
        public static object GeneratePreviewMessageForWebhookTemplateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GeneratePreviewMessageForWebhookTemplateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GenerateRecoveryReportReply? GenerateRecoveryReport
        // GraphQL -> generateRecoveryReport: GenerateRecoveryReportReply! (type)
        public static string GenerateRecoveryReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateRecoveryReport" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateRecoveryReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GenerateRecoveryReportReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? GenerateSupportBundle
        // GraphQL -> generateSupportBundle: AsyncRequestStatus! (type)
        public static string GenerateSupportBundle(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "generateSupportBundle" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateSupportBundleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GenerateTotpSecretReply? GenerateTotpSecret
        // GraphQL -> generateTotpSecret: GenerateTotpSecretReply! (type)
        public static string GenerateTotpSecret(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nuserId: $userId\n)";
            return "generateTotpSecret" + args + "\n{\n" + fs + "}\n";
        }
        public static object GenerateTotpSecretFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GenerateTotpSecretReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UserDownloadUrl? GetDownloadUrl
        // GraphQL -> getDownloadUrl: UserDownloadUrl! (type)
        public static string GetDownloadUrl(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ndownloadId: $downloadId\n)";
            return "getDownloadUrl" + args + "\n{\n" + fs + "}\n";
        }
        public static object GetDownloadUrlFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UserDownloadUrl() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GetHealthMonitorPolicyStatusReply? GetHealthMonitorPolicyStatus
        // GraphQL -> getHealthMonitorPolicyStatus: GetHealthMonitorPolicyStatusReply! (type)
        public static string GetHealthMonitorPolicyStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "getHealthMonitorPolicyStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object GetHealthMonitorPolicyStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GetHealthMonitorPolicyStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GetOrCreateByokAzureAppReply? GetOrCreateByokAzureApp
        // GraphQL -> getOrCreateByokAzureApp: GetOrCreateByokAzureAppReply! (type)
        public static string GetOrCreateByokAzureApp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "getOrCreateByokAzureApp" + args + "\n{\n" + fs + "}\n";
        }
        public static object GetOrCreateByokAzureAppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GetOrCreateByokAzureAppReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GetPendingSlaAssignmentsReply? GetPendingSlaAssignments
        // GraphQL -> getPendingSlaAssignments: GetPendingSlaAssignmentsReply! (type)
        public static string GetPendingSlaAssignments(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "getPendingSlaAssignments" + args + "\n{\n" + fs + "}\n";
        }
        public static object GetPendingSlaAssignmentsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GetPendingSlaAssignmentsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? HideRevealNasShares
        // GraphQL -> hideRevealNasShares: ResponseSuccess! (type)
        public static string HideRevealNasShares(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "hideRevealNasShares" + args + "\n{\n" + fs + "}\n";
        }
        public static object HideRevealNasSharesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? HypervDeleteAllSnapshots
        // GraphQL -> hypervDeleteAllSnapshots: RequestSuccess! (type)
        public static string HypervDeleteAllSnapshots(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "hypervDeleteAllSnapshots" + args + "\n{\n" + fs + "}\n";
        }
        public static object HypervDeleteAllSnapshotsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? HypervOnDemandSnapshot
        // GraphQL -> hypervOnDemandSnapshot: AsyncRequestStatus! (type)
        public static string HypervOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "hypervOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object HypervOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? HypervScvmmDelete
        // GraphQL -> hypervScvmmDelete: ResponseSuccess! (type)
        public static string HypervScvmmDelete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "hypervScvmmDelete" + args + "\n{\n" + fs + "}\n";
        }
        public static object HypervScvmmDeleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> HypervScvmmUpdateReply? HypervScvmmUpdate
        // GraphQL -> hypervScvmmUpdate: HypervScvmmUpdateReply! (type)
        public static string HypervScvmmUpdate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "hypervScvmmUpdate" + args + "\n{\n" + fs + "}\n";
        }
        public static object HypervScvmmUpdateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new HypervScvmmUpdateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> InitializeUploadSessionReply? InitializeUploadSession
        // GraphQL -> initializeUploadSession: InitializeUploadSessionReply! (type)
        public static string InitializeUploadSession(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "initializeUploadSession" + args + "\n{\n" + fs + "}\n";
        }
        public static object InitializeUploadSessionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new InitializeUploadSessionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? InplaceExportHypervVirtualMachine
        // GraphQL -> inplaceExportHypervVirtualMachine: AsyncRequestStatus! (type)
        public static string InplaceExportHypervVirtualMachine(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "inplaceExportHypervVirtualMachine" + args + "\n{\n" + fs + "}\n";
        }
        public static object InplaceExportHypervVirtualMachineFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? InplaceExportNutanixSnapshot
        // GraphQL -> inplaceExportNutanixSnapshot: AsyncRequestStatus! (type)
        public static string InplaceExportNutanixSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "inplaceExportNutanixSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object InplaceExportNutanixSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? InsertCustomerO365App
        // GraphQL -> insertCustomerO365App: RequestStatus! (type)
        public static string InsertCustomerO365App(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "insertCustomerO365App" + args + "\n{\n" + fs + "}\n";
        }
        public static object InsertCustomerO365AppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? InstallIoFilter
        // GraphQL -> installIoFilter: RequestSuccess! (type)
        public static string InstallIoFilter(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "installIoFilter" + args + "\n{\n" + fs + "}\n";
        }
        public static object InstallIoFilterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? InstantRecoverHypervVirtualMachineSnapshot
        // GraphQL -> instantRecoverHypervVirtualMachineSnapshot: AsyncRequestStatus! (type)
        public static string InstantRecoverHypervVirtualMachineSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "instantRecoverHypervVirtualMachineSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object InstantRecoverHypervVirtualMachineSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? InstantRecoverOracleSnapshot
        // GraphQL -> instantRecoverOracleSnapshot: AsyncRequestStatus! (type)
        public static string InstantRecoverOracleSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "instantRecoverOracleSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object InstantRecoverOracleSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> LinuxRbsBulkInstallReply? LinuxRbsBulkInstall
        // GraphQL -> linuxRbsBulkInstall: LinuxRbsBulkInstallReply! (type)
        public static string LinuxRbsBulkInstall(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "linuxRbsBulkInstall" + args + "\n{\n" + fs + "}\n";
        }
        public static object LinuxRbsBulkInstallFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new LinuxRbsBulkInstallReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SupportPortalLogoutReply? LogoutFromRubrikSupportPortal
        // GraphQL -> logoutFromRubrikSupportPortal: SupportPortalLogoutReply! (type)
        public static string LogoutFromRubrikSupportPortal(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "logoutFromRubrikSupportPortal" + args + "\n{\n" + fs + "}\n";
        }
        public static object LogoutFromRubrikSupportPortalFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SupportPortalLogoutReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? MakePrimary
        // GraphQL -> makePrimary: AsyncRequestStatus! (type)
        public static string MakePrimary(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "makePrimary" + args + "\n{\n" + fs + "}\n";
        }
        public static object MakePrimaryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? ManageProtectionForLinkedObjects
        // GraphQL -> manageProtectionForLinkedObjects: CreateOnDemandJobReply! (type)
        public static string ManageProtectionForLinkedObjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "manageProtectionForLinkedObjects" + args + "\n{\n" + fs + "}\n";
        }
        public static object ManageProtectionForLinkedObjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> MapAzureCloudAccountExocomputeSubscriptionReply? MapAzureCloudAccountExocomputeSubscription
        // GraphQL -> mapAzureCloudAccountExocomputeSubscription: MapAzureCloudAccountExocomputeSubscriptionReply! (type)
        public static string MapAzureCloudAccountExocomputeSubscription(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "mapAzureCloudAccountExocomputeSubscription" + args + "\n{\n" + fs + "}\n";
        }
        public static object MapAzureCloudAccountExocomputeSubscriptionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new MapAzureCloudAccountExocomputeSubscriptionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> MapAzureCloudAccountToPersistentStorageLocationReply? MapAzureCloudAccountToPersistentStorageLocation
        // GraphQL -> mapAzureCloudAccountToPersistentStorageLocation: MapAzureCloudAccountToPersistentStorageLocationReply! (type)
        public static string MapAzureCloudAccountToPersistentStorageLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "mapAzureCloudAccountToPersistentStorageLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object MapAzureCloudAccountToPersistentStorageLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new MapAzureCloudAccountToPersistentStorageLocationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> MapCloudAccountExocomputeAccountReply? MapCloudAccountExocomputeAccount
        // GraphQL -> mapCloudAccountExocomputeAccount: MapCloudAccountExocomputeAccountReply! (type)
        public static string MapCloudAccountExocomputeAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "mapCloudAccountExocomputeAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object MapCloudAccountExocomputeAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new MapCloudAccountExocomputeAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> MarkAgentSecondaryCertificateReply? MarkAgentSecondaryCertificate
        // GraphQL -> markAgentSecondaryCertificate: MarkAgentSecondaryCertificateReply! (type)
        public static string MarkAgentSecondaryCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "markAgentSecondaryCertificate" + args + "\n{\n" + fs + "}\n";
        }
        public static object MarkAgentSecondaryCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new MarkAgentSecondaryCertificateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CcProvisionJobReply? MigrateCloudClusterDisks
        // GraphQL -> migrateCloudClusterDisks: CcProvisionJobReply! (type)
        public static string MigrateCloudClusterDisks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "migrateCloudClusterDisks" + args + "\n{\n" + fs + "}\n";
        }
        public static object MigrateCloudClusterDisksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CcProvisionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? MigrateFusionComputeMount
        // GraphQL -> migrateFusionComputeMount: AsyncRequestStatus! (type)
        public static string MigrateFusionComputeMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "migrateFusionComputeMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object MigrateFusionComputeMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? MigrateNutanixMountV1
        // GraphQL -> migrateNutanixMountV1: AsyncRequestStatus! (type)
        public static string MigrateNutanixMountV1(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "migrateNutanixMountV1" + args + "\n{\n" + fs + "}\n";
        }
        public static object MigrateNutanixMountV1FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? MigrateVmDataStore
        // GraphQL -> migrateVmDataStore: AsyncRequestStatus! (type)
        public static string MigrateVmDataStore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "migrateVmDataStore" + args + "\n{\n" + fs + "}\n";
        }
        public static object MigrateVmDataStoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ModifyIpmiReply? ModifyIpmi
        // GraphQL -> modifyIpmi: ModifyIpmiReply! (type)
        public static string ModifyIpmi(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "modifyIpmi" + args + "\n{\n" + fs + "}\n";
        }
        public static object ModifyIpmiFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ModifyIpmiReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> MountDiskReply? MountDisk
        // GraphQL -> mountDisk: MountDiskReply! (type)
        public static string MountDisk(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "mountDisk" + args + "\n{\n" + fs + "}\n";
        }
        public static object MountDiskFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new MountDiskReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? MountNutanixSnapshotV1
        // GraphQL -> mountNutanixSnapshotV1: AsyncRequestStatus! (type)
        public static string MountNutanixSnapshotV1(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "mountNutanixSnapshotV1" + args + "\n{\n" + fs + "}\n";
        }
        public static object MountNutanixSnapshotV1FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? MountNutanixVdisks
        // GraphQL -> mountNutanixVdisks: AsyncRequestStatus! (type)
        public static string MountNutanixVdisks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "mountNutanixVdisks" + args + "\n{\n" + fs + "}\n";
        }
        public static object MountNutanixVdisksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? MountOracleDatabase
        // GraphQL -> mountOracleDatabase: AsyncRequestStatus! (type)
        public static string MountOracleDatabase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "mountOracleDatabase" + args + "\n{\n" + fs + "}\n";
        }
        public static object MountOracleDatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> NotificationForGetLicenseReply? NotificationForGetLicense
        // GraphQL -> notificationForGetLicense: NotificationForGetLicenseReply! (type)
        public static string NotificationForGetLicense(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "notificationForGetLicense" + args + "\n{\n" + fs + "}\n";
        }
        public static object NotificationForGetLicenseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new NotificationForGetLicenseReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> O365OauthConsentCompleteReply? O365OauthConsentComplete
        // GraphQL -> o365OauthConsentComplete: O365OauthConsentCompleteReply! (type)
        public static string O365OauthConsentComplete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "o365OauthConsentComplete" + args + "\n{\n" + fs + "}\n";
        }
        public static object O365OauthConsentCompleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new O365OauthConsentCompleteReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> O365OauthConsentKickoffReply? O365OauthConsentKickoff
        // GraphQL -> o365OauthConsentKickoff: O365OauthConsentKickoffReply! (type)
        public static string O365OauthConsentKickoff(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "o365OauthConsentKickoff" + args + "\n{\n" + fs + "}\n";
        }
        public static object O365OauthConsentKickoffFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new O365OauthConsentKickoffReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> O365PdlGroupsReply? O365PdlGroups
        // GraphQL -> o365PdlGroups: O365PdlGroupsReply! (type)
        public static string O365PdlGroups(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "o365PdlGroups" + args + "\n{\n" + fs + "}\n";
        }
        public static object O365PdlGroupsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new O365PdlGroupsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> O365SaasSetupKickoffReply? O365SaaSsetupKickoff
        // GraphQL -> o365SaaSSetupKickoff: O365SaasSetupKickoffReply! (type)
        public static string O365SaaSsetupKickoff(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "o365SaaSSetupKickoff" + args + "\n{\n" + fs + "}\n";
        }
        public static object O365SaaSsetupKickoffFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new O365SaasSetupKickoffReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AddO365OrgResponse? O365SaasSetupComplete
        // GraphQL -> o365SaasSetupComplete: AddO365OrgResponse! (type)
        public static string O365SaasSetupComplete(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "o365SaasSetupComplete" + args + "\n{\n" + fs + "}\n";
        }
        public static object O365SaasSetupCompleteFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AddO365OrgResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> O365SetupKickoffResp? O365SetupKickoff
        // GraphQL -> o365SetupKickoff: O365SetupKickoffResp! (type)
        public static string O365SetupKickoff(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "o365SetupKickoff" + args + "\n{\n" + fs + "}\n";
        }
        public static object O365SetupKickoffFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new O365SetupKickoffResp() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PatchDb2DatabaseReply? PatchDb2Database
        // GraphQL -> patchDb2Database: PatchDb2DatabaseReply! (type)
        public static string PatchDb2Database(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchDb2Database" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchDb2DatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PatchDb2DatabaseReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PatchDb2InstanceReply? PatchDb2Instance
        // GraphQL -> patchDb2Instance: PatchDb2InstanceReply! (type)
        public static string PatchDb2Instance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchDb2Instance" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchDb2InstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PatchDb2InstanceReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? PatchMongoSource
        // GraphQL -> patchMongoSource: AsyncRequestStatus! (type)
        public static string PatchMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PatchMysqldbInstanceResponse? PatchMysqlInstance
        // GraphQL -> patchMysqlInstance: PatchMysqldbInstanceResponse! (type)
        public static string PatchMysqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchMysqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchMysqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PatchMysqldbInstanceResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PatchNutanixMountV1Reply? PatchNutanixMountV1
        // GraphQL -> patchNutanixMountV1: PatchNutanixMountV1Reply! (type)
        public static string PatchNutanixMountV1(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchNutanixMountV1" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchNutanixMountV1FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PatchNutanixMountV1Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? PatchOpsManagerManagedMongoSource
        // GraphQL -> patchOpsManagerManagedMongoSource: AsyncRequestStatus! (type)
        public static string PatchOpsManagerManagedMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchOpsManagerManagedMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchOpsManagerManagedMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PatchPostgresDbClusterResponse? PatchPostgreSqlDbCluster
        // GraphQL -> patchPostgreSQLDbCluster: PatchPostgresDbClusterResponse! (type)
        public static string PatchPostgreSqlDbCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchPostgreSQLDbCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchPostgreSqlDbClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PatchPostgresDbClusterResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PatchSapHanaSystemReply? PatchSapHanaSystem
        // GraphQL -> patchSapHanaSystem: PatchSapHanaSystemReply! (type)
        public static string PatchSapHanaSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "patchSapHanaSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object PatchSapHanaSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PatchSapHanaSystemReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PauseResumeArchivalUploadJobReply? PauseResumeArchivalUploadJob
        // GraphQL -> pauseResumeArchivalUploadJob: PauseResumeArchivalUploadJobReply! (type)
        public static string PauseResumeArchivalUploadJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "pauseResumeArchivalUploadJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object PauseResumeArchivalUploadJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PauseResumeArchivalUploadJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PauseSlaReply? PauseSla
        // GraphQL -> pauseSla: PauseSlaReply! (type)
        public static string PauseSla(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "pauseSla" + args + "\n{\n" + fs + "}\n";
        }
        public static object PauseSlaFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PauseSlaReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PauseTargetReply? PauseTarget
        // GraphQL -> pauseTarget: PauseTargetReply! (type)
        public static string PauseTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "pauseTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object PauseTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PauseTargetReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PitRestoreMysqldbInstanceResponse? PitRestoreMysqlInstance
        // GraphQL -> pitRestoreMysqlInstance: PitRestoreMysqldbInstanceResponse! (type)
        public static string PitRestoreMysqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "pitRestoreMysqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object PitRestoreMysqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PitRestoreMysqldbInstanceResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PitRestorePostgresDbClusterResponse? PitRestorePostgreSqlDbCluster
        // GraphQL -> pitRestorePostgreSQLDbCluster: PitRestorePostgresDbClusterResponse! (type)
        public static string PitRestorePostgreSqlDbCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "pitRestorePostgreSQLDbCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object PitRestorePostgreSqlDbClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PitRestorePostgresDbClusterResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PrepareAwsCloudAccountDeletionReply? PrepareAwsCloudAccountDeletion
        // GraphQL -> prepareAwsCloudAccountDeletion: PrepareAwsCloudAccountDeletionReply! (type)
        public static string PrepareAwsCloudAccountDeletion(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "prepareAwsCloudAccountDeletion" + args + "\n{\n" + fs + "}\n";
        }
        public static object PrepareAwsCloudAccountDeletionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PrepareAwsCloudAccountDeletionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PrepareFeatureUpdateForAwsCloudAccountReply? PrepareFeatureUpdateForAwsCloudAccount
        // GraphQL -> prepareFeatureUpdateForAwsCloudAccount: PrepareFeatureUpdateForAwsCloudAccountReply! (type)
        public static string PrepareFeatureUpdateForAwsCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "prepareFeatureUpdateForAwsCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object PrepareFeatureUpdateForAwsCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PrepareFeatureUpdateForAwsCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PromoteHostPostForestRestoreReply? PromoteHostPostForestRestore
        // GraphQL -> promoteHostPostForestRestore: PromoteHostPostForestRestoreReply! (type)
        public static string PromoteHostPostForestRestore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "promoteHostPostForestRestore" + args + "\n{\n" + fs + "}\n";
        }
        public static object PromoteHostPostForestRestoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PromoteHostPostForestRestoreReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ProvisionCloudDirectCloudVmReply? ProvisionCloudDirectCloudVm
        // GraphQL -> provisionCloudDirectCloudVm: ProvisionCloudDirectCloudVmReply! (type)
        public static string ProvisionCloudDirectCloudVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "provisionCloudDirectCloudVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object ProvisionCloudDirectCloudVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ProvisionCloudDirectCloudVmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ProvisionCloudDirectContainerReply? ProvisionCloudDirectContainer
        // GraphQL -> provisionCloudDirectContainer: ProvisionCloudDirectContainerReply! (type)
        public static string ProvisionCloudDirectContainer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "provisionCloudDirectContainer" + args + "\n{\n" + fs + "}\n";
        }
        public static object ProvisionCloudDirectContainerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ProvisionCloudDirectContainerReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PutSmbConfigurationReply? PutSmbConfiguration
        // GraphQL -> putSmbConfiguration: PutSmbConfigurationReply! (type)
        public static string PutSmbConfiguration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "putSmbConfiguration" + args + "\n{\n" + fs + "}\n";
        }
        public static object PutSmbConfigurationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PutSmbConfigurationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> QuarantineThreatHuntMatchesReply? QuarantineThreatHuntMatches
        // GraphQL -> quarantineThreatHuntMatches: QuarantineThreatHuntMatchesReply! (type)
        public static string QuarantineThreatHuntMatches(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "quarantineThreatHuntMatches" + args + "\n{\n" + fs + "}\n";
        }
        public static object QuarantineThreatHuntMatchesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new QuarantineThreatHuntMatchesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CcProvisionJobReply? RecoverCloudCluster
        // GraphQL -> recoverCloudCluster: CcProvisionJobReply! (type)
        public static string RecoverCloudCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverCloudCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverCloudClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CcProvisionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverCloudDirectMultiPaths
        // GraphQL -> recoverCloudDirectMultiPaths: AsyncRequestStatus! (type)
        public static string RecoverCloudDirectMultiPaths(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverCloudDirectMultiPaths" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverCloudDirectMultiPathsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverCloudDirectNasShare
        // GraphQL -> recoverCloudDirectNasShare: AsyncRequestStatus! (type)
        public static string RecoverCloudDirectNasShare(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverCloudDirectNasShare" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverCloudDirectNasShareFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverCloudDirectPath
        // GraphQL -> recoverCloudDirectPath: AsyncRequestStatus! (type)
        public static string RecoverCloudDirectPath(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverCloudDirectPath" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverCloudDirectPathFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RecoverCloudNativeApplicationReply? RecoverCloudNativeApplication
        // GraphQL -> recoverCloudNativeApplication: RecoverCloudNativeApplicationReply! (type)
        public static string RecoverCloudNativeApplication(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverCloudNativeApplication" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverCloudNativeApplicationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RecoverCloudNativeApplicationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RecoverDevOpsRepositoryReply? RecoverDevOpsRepository
        // GraphQL -> recoverDevOpsRepository: RecoverDevOpsRepositoryReply! (type)
        public static string RecoverDevOpsRepository(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverDevOpsRepository" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverDevOpsRepositoryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RecoverDevOpsRepositoryReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RecoverGlueIcebergTableSnapshotReply? RecoverGlueIcebergTableSnapshot
        // GraphQL -> recoverGlueIcebergTableSnapshot: RecoverGlueIcebergTableSnapshotReply! (type)
        public static string RecoverGlueIcebergTableSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverGlueIcebergTableSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverGlueIcebergTableSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RecoverGlueIcebergTableSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverMongoCluster
        // GraphQL -> recoverMongoCluster: AsyncRequestStatus! (type)
        public static string RecoverMongoCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverMongoCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverMongoClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverMongoSource
        // GraphQL -> recoverMongoSource: AsyncRequestStatus! (type)
        public static string RecoverMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RecoverOktaTenantReply? RecoverOktaTenant
        // GraphQL -> recoverOktaTenant: RecoverOktaTenantReply! (type)
        public static string RecoverOktaTenant(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverOktaTenant" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverOktaTenantFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RecoverOktaTenantReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverOpsManagerManagedMongoSource
        // GraphQL -> recoverOpsManagerManagedMongoSource: AsyncRequestStatus! (type)
        public static string RecoverOpsManagerManagedMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverOpsManagerManagedMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverOpsManagerManagedMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RecoverS3TablesIcebergTableSnapshotReply? RecoverS3TablesIcebergTableSnapshot
        // GraphQL -> recoverS3TablesIcebergTableSnapshot: RecoverS3TablesIcebergTableSnapshotReply! (type)
        public static string RecoverS3TablesIcebergTableSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverS3TablesIcebergTableSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverS3TablesIcebergTableSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RecoverS3TablesIcebergTableSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverSapHanaDatabaseToFullBackup
        // GraphQL -> recoverSapHanaDatabaseToFullBackup: AsyncRequestStatus! (type)
        public static string RecoverSapHanaDatabaseToFullBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverSapHanaDatabaseToFullBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverSapHanaDatabaseToFullBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RecoverSapHanaDatabaseToPointInTime
        // GraphQL -> recoverSapHanaDatabaseToPointInTime: AsyncRequestStatus! (type)
        public static string RecoverSapHanaDatabaseToPointInTime(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "recoverSapHanaDatabaseToPointInTime" + args + "\n{\n" + fs + "}\n";
        }
        public static object RecoverSapHanaDatabaseToPointInTimeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RefreshCloudNativeApplicationReply? RefreshCloudNativeApplication
        // GraphQL -> refreshCloudNativeApplication: RefreshCloudNativeApplicationReply! (type)
        public static string RefreshCloudNativeApplication(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshCloudNativeApplication" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshCloudNativeApplicationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RefreshCloudNativeApplicationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshDb2Database
        // GraphQL -> refreshDb2Database: AsyncRequestStatus! (type)
        public static string RefreshDb2Database(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshDb2Database" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshDb2DatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RefreshDevOpsOrganizationsReply? RefreshDevOpsOrganizations
        // GraphQL -> refreshDevOpsOrganizations: RefreshDevOpsOrganizationsReply! (type)
        public static string RefreshDevOpsOrganizations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshDevOpsOrganizations" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshDevOpsOrganizationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RefreshDevOpsOrganizationsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshDomain
        // GraphQL -> refreshDomain: AsyncRequestStatus! (type)
        public static string RefreshDomain(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshDomain" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshDomainFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshFusionComputeVrm
        // GraphQL -> refreshFusionComputeVrm: AsyncRequestStatus! (type)
        public static string RefreshFusionComputeVrm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshFusionComputeVrm" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshFusionComputeVrmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GlobalManagerConnectivity? RefreshGlobalManagerConnectivityStatus
        // GraphQL -> refreshGlobalManagerConnectivityStatus: GlobalManagerConnectivity! (type)
        public static string RefreshGlobalManagerConnectivityStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nclusterUuid: $clusterUuid\n)";
            return "refreshGlobalManagerConnectivityStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshGlobalManagerConnectivityStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GlobalManagerConnectivity() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RefreshHarmfulLifecyclePoliciesReply? RefreshHarmfulLifecyclePolicies
        // GraphQL -> refreshHarmfulLifecyclePolicies: RefreshHarmfulLifecyclePoliciesReply! (type)
        public static string RefreshHarmfulLifecyclePolicies(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "refreshHarmfulLifecyclePolicies" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshHarmfulLifecyclePoliciesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RefreshHarmfulLifecyclePoliciesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RefreshHostReply? RefreshHost
        // GraphQL -> refreshHost: RefreshHostReply! (type)
        public static string RefreshHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RefreshHostReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshHypervScvmm
        // GraphQL -> refreshHypervScvmm: AsyncRequestStatus! (type)
        public static string RefreshHypervScvmm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshHypervScvmm" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshHypervScvmmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshHypervServer
        // GraphQL -> refreshHypervServer: AsyncRequestStatus! (type)
        public static string RefreshHypervServer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshHypervServer" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshHypervServerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RefreshK8sCluster
        // GraphQL -> refreshK8sCluster: CreateOnDemandJobReply! (type)
        public static string RefreshK8sCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshK8sCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshK8sClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshK8sV2Cluster
        // GraphQL -> refreshK8sV2Cluster: AsyncRequestStatus! (type)
        public static string RefreshK8sV2Cluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshK8sV2Cluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshK8sV2ClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshMysqlInstance
        // GraphQL -> refreshMysqlInstance: AsyncRequestStatus! (type)
        public static string RefreshMysqlInstance(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshMysqlInstance" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshMysqlInstanceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RefreshNasSystemsReply? RefreshNasSystems
        // GraphQL -> refreshNasSystems: RefreshNasSystemsReply! (type)
        public static string RefreshNasSystems(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshNasSystems" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshNasSystemsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RefreshNasSystemsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshNutanixCluster
        // GraphQL -> refreshNutanixCluster: AsyncRequestStatus! (type)
        public static string RefreshNutanixCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshNutanixCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshNutanixClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? RefreshNutanixPrismCentral
        // GraphQL -> refreshNutanixPrismCentral: BatchAsyncRequestStatus! (type)
        public static string RefreshNutanixPrismCentral(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshNutanixPrismCentral" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshNutanixPrismCentralFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RefreshO365Org
        // GraphQL -> refreshO365Org: CreateOnDemandJobReply! (type)
        public static string RefreshO365Org(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\norgId: $orgId\n)";
            return "refreshO365Org" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshO365OrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshOracleDatabase
        // GraphQL -> refreshOracleDatabase: AsyncRequestStatus! (type)
        public static string RefreshOracleDatabase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshOracleDatabase" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshOracleDatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshPostgreSqlDbCluster
        // GraphQL -> refreshPostgreSQLDbCluster: AsyncRequestStatus! (type)
        public static string RefreshPostgreSqlDbCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshPostgreSQLDbCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshPostgreSqlDbClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RefreshStorageArraysReply? RefreshStorageArrays
        // GraphQL -> refreshStorageArrays: RefreshStorageArraysReply! (type)
        public static string RefreshStorageArrays(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshStorageArrays" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshStorageArraysFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RefreshStorageArraysReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RefreshVsphereVcenter
        // GraphQL -> refreshVsphereVcenter: AsyncRequestStatus! (type)
        public static string RefreshVsphereVcenter(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "refreshVsphereVcenter" + args + "\n{\n" + fs + "}\n";
        }
        public static object RefreshVsphereVcenterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> K8sManifestResponse? RegenerateK8sManifest
        // GraphQL -> regenerateK8sManifest: K8sManifestResponse! (type)
        public static string RegenerateK8sManifest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "regenerateK8sManifest" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegenerateK8sManifestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new K8sManifestResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? RegisterAgentHypervVirtualMachine
        // GraphQL -> registerAgentHypervVirtualMachine: RequestSuccess! (type)
        public static string RegisterAgentHypervVirtualMachine(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerAgentHypervVirtualMachine" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegisterAgentHypervVirtualMachineFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? RegisterAgentNutanixVm
        // GraphQL -> registerAgentNutanixVm: RequestSuccess! (type)
        public static string RegisterAgentNutanixVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerAgentNutanixVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegisterAgentNutanixVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RegisterArchivalMigrationReply? RegisterArchivalMigration
        // GraphQL -> registerArchivalMigration: RegisterArchivalMigrationReply! (type)
        public static string RegisterArchivalMigration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerArchivalMigration" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegisterArchivalMigrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RegisterArchivalMigrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RegisterAwsFeatureArtifactsReply? RegisterAwsFeatureArtifacts
        // GraphQL -> registerAwsFeatureArtifacts: RegisterAwsFeatureArtifactsReply! (type)
        public static string RegisterAwsFeatureArtifacts(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerAwsFeatureArtifacts" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegisterAwsFeatureArtifactsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RegisterAwsFeatureArtifactsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RegisterCloudClusterReply? RegisterCloudCluster
        // GraphQL -> registerCloudCluster: RegisterCloudClusterReply! (type)
        public static string RegisterCloudCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerCloudCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegisterCloudClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RegisterCloudClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RegisterHypervScvmm
        // GraphQL -> registerHypervScvmm: AsyncRequestStatus! (type)
        public static string RegisterHypervScvmm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerHypervScvmm" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegisterHypervScvmmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RegisterNasSystemReply? RegisterNasSystem
        // GraphQL -> registerNasSystem: RegisterNasSystemReply! (type)
        public static string RegisterNasSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "registerNasSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object RegisterNasSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RegisterNasSystemReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RekeyArchivalLocationReply? RekeyArchivalLocationMasterKeyWithAwsKmsKey
        // GraphQL -> rekeyArchivalLocationMasterKeyWithAwsKmsKey: RekeyArchivalLocationReply! (type)
        public static string RekeyArchivalLocationMasterKeyWithAwsKmsKey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "rekeyArchivalLocationMasterKeyWithAwsKmsKey" + args + "\n{\n" + fs + "}\n";
        }
        public static object RekeyArchivalLocationMasterKeyWithAwsKmsKeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RekeyArchivalLocationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RekeyArchivalLocationReply? RekeyArchivalLocationMasterKeyWithAzureKeyVaultKey
        // GraphQL -> rekeyArchivalLocationMasterKeyWithAzureKeyVaultKey: RekeyArchivalLocationReply! (type)
        public static string RekeyArchivalLocationMasterKeyWithAzureKeyVaultKey(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "rekeyArchivalLocationMasterKeyWithAzureKeyVaultKey" + args + "\n{\n" + fs + "}\n";
        }
        public static object RekeyArchivalLocationMasterKeyWithAzureKeyVaultKeyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RekeyArchivalLocationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RemoveAgentCloudPolicyPacksReply? RemoveAgentCloudPolicyPacks
        // GraphQL -> removeAgentCloudPolicyPacks: RemoveAgentCloudPolicyPacksReply! (type)
        public static string RemoveAgentCloudPolicyPacks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeAgentCloudPolicyPacks" + args + "\n{\n" + fs + "}\n";
        }
        public static object RemoveAgentCloudPolicyPacksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RemoveAgentCloudPolicyPacksReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CcProvisionJobReply? RemoveClusterNodes
        // GraphQL -> removeClusterNodes: CcProvisionJobReply! (type)
        public static string RemoveClusterNodes(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeClusterNodes" + args + "\n{\n" + fs + "}\n";
        }
        public static object RemoveClusterNodesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CcProvisionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? RemoveDisk
        // GraphQL -> removeDisk: ResponseSuccess! (type)
        public static string RemoveDisk(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeDisk" + args + "\n{\n" + fs + "}\n";
        }
        public static object RemoveDiskFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RemoveNodeForReplacementReply? RemoveNodeForReplacement
        // GraphQL -> removeNodeForReplacement: RemoveNodeForReplacementReply! (type)
        public static string RemoveNodeForReplacement(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeNodeForReplacement" + args + "\n{\n" + fs + "}\n";
        }
        public static object RemoveNodeForReplacementFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RemoveNodeForReplacementReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? RemoveProxyConfig
        // GraphQL -> removeProxyConfig: ResponseSuccess! (type)
        public static string RemoveProxyConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeProxyConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object RemoveProxyConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RemoveUploadRecordReply? RemoveUploadRecord
        // GraphQL -> removeUploadRecord: RemoveUploadRecordReply! (type)
        public static string RemoveUploadRecord(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeUploadRecord" + args + "\n{\n" + fs + "}\n";
        }
        public static object RemoveUploadRecordFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RemoveUploadRecordReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RemoveVlansReply? RemoveVlans
        // GraphQL -> removeVlans: RemoveVlansReply! (type)
        public static string RemoveVlans(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "removeVlans" + args + "\n{\n" + fs + "}\n";
        }
        public static object RemoveVlansFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RemoveVlansReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ReopenSupportCaseReply? ReopenSupportCase
        // GraphQL -> reopenSupportCase: ReopenSupportCaseReply! (type)
        public static string ReopenSupportCase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "reopenSupportCase" + args + "\n{\n" + fs + "}\n";
        }
        public static object ReopenSupportCaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ReopenSupportCaseReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ReplaceClusterNodeReply? ReplaceClusterNode
        // GraphQL -> replaceClusterNode: ReplaceClusterNodeReply! (type)
        public static string ReplaceClusterNode(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "replaceClusterNode" + args + "\n{\n" + fs + "}\n";
        }
        public static object ReplaceClusterNodeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ReplaceClusterNodeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestPersistentExoclusterReply? RequestPersistentExocluster
        // GraphQL -> requestPersistentExocluster: RequestPersistentExoclusterReply! (type)
        public static string RequestPersistentExocluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "requestPersistentExocluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RequestPersistentExoclusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestPersistentExoclusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestPureStorageProtectionGroupForceFullSnapshotReply? RequestPureStorageProtectionGroupForceFullSnapshot
        // GraphQL -> requestPureStorageProtectionGroupForceFullSnapshot: RequestPureStorageProtectionGroupForceFullSnapshotReply! (type)
        public static string RequestPureStorageProtectionGroupForceFullSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "requestPureStorageProtectionGroupForceFullSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RequestPureStorageProtectionGroupForceFullSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestPureStorageProtectionGroupForceFullSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ReseedLogShippingSecondary
        // GraphQL -> reseedLogShippingSecondary: AsyncRequestStatus! (type)
        public static string ReseedLogShippingSecondary(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "reseedLogShippingSecondary" + args + "\n{\n" + fs + "}\n";
        }
        public static object ReseedLogShippingSecondaryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResetPasskeysReply? ResetPasskeys
        // GraphQL -> resetPasskeys: ResetPasskeysReply! (type)
        public static string ResetPasskeys(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resetPasskeys" + args + "\n{\n" + fs + "}\n";
        }
        public static object ResetPasskeysFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResetPasskeysReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? ResizeDisk
        // GraphQL -> resizeDisk: ResponseSuccess! (type)
        public static string ResizeDisk(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resizeDisk" + args + "\n{\n" + fs + "}\n";
        }
        public static object ResizeDiskFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ResizeManagedVolume
        // GraphQL -> resizeManagedVolume: AsyncRequestStatus! (type)
        public static string ResizeManagedVolume(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resizeManagedVolume" + args + "\n{\n" + fs + "}\n";
        }
        public static object ResizeManagedVolumeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? ResolveVolumeGroupsConflict
        // GraphQL -> resolveVolumeGroupsConflict: RequestSuccess! (type)
        public static string ResolveVolumeGroupsConflict(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resolveVolumeGroupsConflict" + args + "\n{\n" + fs + "}\n";
        }
        public static object ResolveVolumeGroupsConflictFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RestoreActiveDirectoryForest
        // GraphQL -> restoreActiveDirectoryForest: CreateOnDemandJobReply! (type)
        public static string RestoreActiveDirectoryForest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreActiveDirectoryForest" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreActiveDirectoryForestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RestoreActiveDirectoryForestV2Reply? RestoreActiveDirectoryForestV2
        // GraphQL -> restoreActiveDirectoryForestV2: RestoreActiveDirectoryForestV2Reply! (type)
        public static string RestoreActiveDirectoryForestV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreActiveDirectoryForestV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreActiveDirectoryForestV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RestoreActiveDirectoryForestV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreActiveDirectoryObjects
        // GraphQL -> restoreActiveDirectoryObjects: AsyncRequestStatus! (type)
        public static string RestoreActiveDirectoryObjects(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreActiveDirectoryObjects" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreActiveDirectoryObjectsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RestoreAzureAdObjectsWithPasswordsReply? RestoreAzureAdObjectsWithPasswords
        // GraphQL -> restoreAzureAdObjectsWithPasswords: RestoreAzureAdObjectsWithPasswordsReply! (type)
        public static string RestoreAzureAdObjectsWithPasswords(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreAzureAdObjectsWithPasswords" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreAzureAdObjectsWithPasswordsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RestoreAzureAdObjectsWithPasswordsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreDomainControllerSnapshot
        // GraphQL -> restoreDomainControllerSnapshot: AsyncRequestStatus! (type)
        public static string RestoreDomainControllerSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreDomainControllerSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreDomainControllerSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreFilesFromFusionComputeSnapshot
        // GraphQL -> restoreFilesFromFusionComputeSnapshot: AsyncRequestStatus! (type)
        public static string RestoreFilesFromFusionComputeSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreFilesFromFusionComputeSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreFilesFromFusionComputeSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreFilesNutanixSnapshot
        // GraphQL -> restoreFilesNutanixSnapshot: AsyncRequestStatus! (type)
        public static string RestoreFilesNutanixSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreFilesNutanixSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreFilesNutanixSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreHypervVirtualMachineSnapshotFiles
        // GraphQL -> restoreHypervVirtualMachineSnapshotFiles: AsyncRequestStatus! (type)
        public static string RestoreHypervVirtualMachineSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreHypervVirtualMachineSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreHypervVirtualMachineSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RestoreK8sNamespace
        // GraphQL -> restoreK8sNamespace: CreateOnDemandJobReply! (type)
        public static string RestoreK8sNamespace(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreK8sNamespace" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreK8sNamespaceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreK8sProtectionSetSnapshot
        // GraphQL -> restoreK8sProtectionSetSnapshot: AsyncRequestStatus! (type)
        public static string RestoreK8sProtectionSetSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreK8sProtectionSetSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreK8sProtectionSetSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreMssqlDatabase
        // GraphQL -> restoreMssqlDatabase: AsyncRequestStatus! (type)
        public static string RestoreMssqlDatabase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreMssqlDatabase" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreMssqlDatabaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreNutanixVmSnapshotFilesFromArchivalLocation
        // GraphQL -> restoreNutanixVmSnapshotFilesFromArchivalLocation: AsyncRequestStatus! (type)
        public static string RestoreNutanixVmSnapshotFilesFromArchivalLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreNutanixVmSnapshotFilesFromArchivalLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreNutanixVmSnapshotFilesFromArchivalLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RestoreO365FullTeams
        // GraphQL -> restoreO365FullTeams: CreateOnDemandJobReply! (type)
        public static string RestoreO365FullTeams(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreO365FullTeams" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreO365FullTeamsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RestoreO365Mailbox
        // GraphQL -> restoreO365Mailbox: CreateOnDemandJobReply! (type)
        public static string RestoreO365Mailbox(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nrestoreConfig: $restoreConfig\n)";
            return "restoreO365Mailbox" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreO365MailboxFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<CreateOnDemandJobReply>? RestoreO365MailboxV2
        // GraphQL -> restoreO365MailboxV2: [CreateOnDemandJobReply!]! (type)
        public static string RestoreO365MailboxV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreO365MailboxV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreO365MailboxV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<CreateOnDemandJobReply>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RestoreO365Snappable
        // GraphQL -> restoreO365Snappable: CreateOnDemandJobReply! (type)
        public static string RestoreO365Snappable(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreO365Snappable" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreO365SnappableFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RestoreO365TeamsConversations
        // GraphQL -> restoreO365TeamsConversations: CreateOnDemandJobReply! (type)
        public static string RestoreO365TeamsConversations(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreO365TeamsConversations" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreO365TeamsConversationsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CreateOnDemandJobReply? RestoreO365TeamsFiles
        // GraphQL -> restoreO365TeamsFiles: CreateOnDemandJobReply! (type)
        public static string RestoreO365TeamsFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreO365TeamsFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreO365TeamsFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CreateOnDemandJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreOpenstackVmSnapshotFiles
        // GraphQL -> restoreOpenstackVmSnapshotFiles: AsyncRequestStatus! (type)
        public static string RestoreOpenstackVmSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreOpenstackVmSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreOpenstackVmSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreOracleLogs
        // GraphQL -> restoreOracleLogs: AsyncRequestStatus! (type)
        public static string RestoreOracleLogs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreOracleLogs" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreOracleLogsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RestorePostgresDbClusterSnapshotResponse? RestorePostgreSqlDbClusterToSnapshot
        // GraphQL -> restorePostgreSQLDbClusterToSnapshot: RestorePostgresDbClusterSnapshotResponse! (type)
        public static string RestorePostgreSqlDbClusterToSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restorePostgreSQLDbClusterToSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestorePostgreSqlDbClusterToSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RestorePostgresDbClusterSnapshotResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RestorePostgreSqlDbClusterReply? RestorePostgreSqlDbCluster
        // GraphQL -> restorePostgreSqlDbCluster: RestorePostgreSqlDbClusterReply! (type)
        public static string RestorePostgreSqlDbCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restorePostgreSqlDbCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestorePostgreSqlDbClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RestorePostgreSqlDbClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreSapHanaSystemStorage
        // GraphQL -> restoreSapHanaSystemStorage: AsyncRequestStatus! (type)
        public static string RestoreSapHanaSystemStorage(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreSapHanaSystemStorage" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreSapHanaSystemStorageFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RestoreVolumeGroupSnapshotFiles
        // GraphQL -> restoreVolumeGroupSnapshotFiles: AsyncRequestStatus! (type)
        public static string RestoreVolumeGroupSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "restoreVolumeGroupSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object RestoreVolumeGroupSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResumeTargetReply? ResumeTarget
        // GraphQL -> resumeTarget: ResumeTargetReply! (type)
        public static string ResumeTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "resumeTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object ResumeTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResumeTargetReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RetryAddMongoSource
        // GraphQL -> retryAddMongoSource: AsyncRequestStatus! (type)
        public static string RetryAddMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "retryAddMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object RetryAddMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? RetryAddOpsManagerManagedMongoSource
        // GraphQL -> retryAddOpsManagerManagedMongoSource: AsyncRequestStatus! (type)
        public static string RetryAddOpsManagerManagedMongoSource(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "retryAddOpsManagerManagedMongoSource" + args + "\n{\n" + fs + "}\n";
        }
        public static object RetryAddOpsManagerManagedMongoSourceFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RetryBackupResp? RetryBackup
        // GraphQL -> retryBackup: RetryBackupResp! (type)
        public static string RetryBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nbackupObjects: $backupObjects\nbackupRunConfig: $backupRunConfig\n)";
            return "retryBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object RetryBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RetryBackupResp() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DownloadPackageReply? RetryDownloadPackageJob
        // GraphQL -> retryDownloadPackageJob: DownloadPackageReply! (type)
        public static string RetryDownloadPackageJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nclusterUuid: $clusterUuid\n)";
            return "retryDownloadPackageJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object RetryDownloadPackageJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DownloadPackageReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RotateServiceAccountSecretReply? RotateServiceAccountSecret
        // GraphQL -> rotateServiceAccountSecret: RotateServiceAccountSecretReply! (type)
        public static string RotateServiceAccountSecret(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "rotateServiceAccountSecret" + args + "\n{\n" + fs + "}\n";
        }
        public static object RotateServiceAccountSecretFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RotateServiceAccountSecretReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RunActiveDirectoryForestRestoreFailedHealthChecksReply? RunActiveDirectoryForestRestoreFailedHealthChecks
        // GraphQL -> runActiveDirectoryForestRestoreFailedHealthChecks: RunActiveDirectoryForestRestoreFailedHealthChecksReply! (type)
        public static string RunActiveDirectoryForestRestoreFailedHealthChecks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "runActiveDirectoryForestRestoreFailedHealthChecks" + args + "\n{\n" + fs + "}\n";
        }
        public static object RunActiveDirectoryForestRestoreFailedHealthChecksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RunActiveDirectoryForestRestoreFailedHealthChecksReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RunCustomAnalyzerReply? RunCustomAnalyzer
        // GraphQL -> runCustomAnalyzer: RunCustomAnalyzerReply! (type)
        public static string RunCustomAnalyzer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "runCustomAnalyzer" + args + "\n{\n" + fs + "}\n";
        }
        public static object RunCustomAnalyzerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RunCustomAnalyzerReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<UpgradeJobReplyWithUuid>? ScheduleUpgradeBatchJob
        // GraphQL -> scheduleUpgradeBatchJob: [UpgradeJobReplyWithUuid!]! (type)
        public static string ScheduleUpgradeBatchJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nlistClusterUuid: $listClusterUuid\nmode: $mode\naction: $action\nversion: $version\nscheduleAt: $scheduleAt\ncontext_tag: $context_tag\n)";
            return "scheduleUpgradeBatchJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object ScheduleUpgradeBatchJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<UpgradeJobReplyWithUuid>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SeedEnabledPoliciesReply? SeedEnabledPolicies
        // GraphQL -> seedEnabledPolicies: SeedEnabledPoliciesReply! (type)
        public static string SeedEnabledPolicies(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "seedEnabledPolicies" + args + "\n{\n" + fs + "}\n";
        }
        public static object SeedEnabledPoliciesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SeedEnabledPoliciesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SeedInitialPoliciesReply? SeedInitialPolicies
        // GraphQL -> seedInitialPolicies: SeedInitialPoliciesReply! (type)
        public static string SeedInitialPolicies(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "";
            return "seedInitialPolicies" + args + "\n{\n" + fs + "}\n";
        }
        public static object SeedInitialPoliciesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SeedInitialPoliciesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SendPdfReportReply? SendPdfReport
        // GraphQL -> sendPdfReport: SendPdfReportReply! (type)
        public static string SendPdfReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "sendPdfReport" + args + "\n{\n" + fs + "}\n";
        }
        public static object SendPdfReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SendPdfReportReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncDownloadReply? SendScheduledReportAsync
        // GraphQL -> sendScheduledReportAsync: AsyncDownloadReply! (type)
        public static string SendScheduledReportAsync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "sendScheduledReportAsync" + args + "\n{\n" + fs + "}\n";
        }
        public static object SendScheduledReportAsyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncDownloadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SendTestMessageToExistingWebhookReply? SendTestMessageToExistingWebhook
        // GraphQL -> sendTestMessageToExistingWebhook: SendTestMessageToExistingWebhookReply! (type)
        public static string SendTestMessageToExistingWebhook(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "sendTestMessageToExistingWebhook" + args + "\n{\n" + fs + "}\n";
        }
        public static object SendTestMessageToExistingWebhookFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SendTestMessageToExistingWebhookReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SendTestMessageToWebhookReply? SendTestMessageToWebhook
        // GraphQL -> sendTestMessageToWebhook: SendTestMessageToWebhookReply! (type)
        public static string SendTestMessageToWebhook(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "sendTestMessageToWebhook" + args + "\n{\n" + fs + "}\n";
        }
        public static object SendTestMessageToWebhookFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SendTestMessageToWebhookReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetAnalyzerRisksReply? SetAnalyzerRisks
        // GraphQL -> setAnalyzerRisks: SetAnalyzerRisksReply! (type)
        public static string SetAnalyzerRisks(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setAnalyzerRisks" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetAnalyzerRisksFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetAnalyzerRisksReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetBrandLogoReply? SetBrandLogo
        // GraphQL -> setBrandLogo: SetBrandLogoReply! (type)
        public static string SetBrandLogo(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setBrandLogo" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetBrandLogoFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetBrandLogoReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetCephSettingsReply? SetCephSettings
        // GraphQL -> setCephSettings: SetCephSettingsReply! (type)
        public static string SetCephSettings(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCephSettings" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetCephSettingsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetCephSettingsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetCloudDirectGlobalSmbSettingsReply? SetCloudDirectGlobalSmbSettings
        // GraphQL -> setCloudDirectGlobalSmbSettings: SetCloudDirectGlobalSmbSettingsReply! (type)
        public static string SetCloudDirectGlobalSmbSettings(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCloudDirectGlobalSmbSettings" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetCloudDirectGlobalSmbSettingsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetCloudDirectGlobalSmbSettingsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetClusterKmsKeyIdReply? SetClusterKmsKeyId
        // GraphQL -> setClusterKmsKeyId: SetClusterKmsKeyIdReply! (type)
        public static string SetClusterKmsKeyId(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setClusterKmsKeyId" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetClusterKmsKeyIdFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetClusterKmsKeyIdReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetCoordinatorLabelsReply? SetCoordinatorLabels
        // GraphQL -> setCoordinatorLabels: SetCoordinatorLabelsReply! (type)
        public static string SetCoordinatorLabels(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setCoordinatorLabels" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetCoordinatorLabelsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetCoordinatorLabelsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetDatastoreFreespaceThresholdsReply? SetDatastoreFreespaceThresholds
        // GraphQL -> setDatastoreFreespaceThresholds: SetDatastoreFreespaceThresholdsReply! (type)
        public static string SetDatastoreFreespaceThresholds(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setDatastoreFreespaceThresholds" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetDatastoreFreespaceThresholdsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetDatastoreFreespaceThresholdsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetHostRbsNetworkLimitReply? SetHostRbsNetworkLimit
        // GraphQL -> setHostRbsNetworkLimit: SetHostRbsNetworkLimitReply! (type)
        public static string SetHostRbsNetworkLimit(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setHostRbsNetworkLimit" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetHostRbsNetworkLimitFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetHostRbsNetworkLimitReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetMissingClusterStatusReply? SetMissingClusterStatus
        // GraphQL -> setMissingClusterStatus: SetMissingClusterStatusReply! (type)
        public static string SetMissingClusterStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setMissingClusterStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetMissingClusterStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetMissingClusterStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestStatus? SetO365ServiceAccount
        // GraphQL -> setO365ServiceAccount: RequestStatus! (type)
        public static string SetO365ServiceAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nusername: $username\nappPassword: $appPassword\norgId: $orgId\n)";
            return "setO365ServiceAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetO365ServiceAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetPasskeyConfigReply? SetPasskeyConfig
        // GraphQL -> setPasskeyConfig: SetPasskeyConfigReply! (type)
        public static string SetPasskeyConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setPasskeyConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetPasskeyConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetPasskeyConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetSelfServeRollingUpgradeReply? SetSelfServeRollingUpgrade
        // GraphQL -> setSelfServeRollingUpgrade: SetSelfServeRollingUpgradeReply! (type)
        public static string SetSelfServeRollingUpgrade(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setSelfServeRollingUpgrade" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetSelfServeRollingUpgradeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetSelfServeRollingUpgradeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetUpgradeTypeReply? SetUpgradeType
        // GraphQL -> setUpgradeType: SetUpgradeTypeReply! (type)
        public static string SetUpgradeType(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setUpgradeType" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetUpgradeTypeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetUpgradeTypeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetUserSessionManagementConfigReply? SetUserSessionManagementConfig
        // GraphQL -> setUserSessionManagementConfig: SetUserSessionManagementConfigReply! (type)
        public static string SetUserSessionManagementConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setUserSessionManagementConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetUserSessionManagementConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetUserSessionManagementConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UserSetting? SetUserSetting
        // GraphQL -> setUserSetting: UserSetting! (type)
        public static string SetUserSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nuserSetting: $userSetting\nisOrgSpecificSetting: $isOrgSpecificSetting\n)";
            return "setUserSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetUserSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UserSetting() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? SetWebSignedCertificate
        // GraphQL -> setWebSignedCertificate: AsyncRequestStatus! (type)
        public static string SetWebSignedCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setWebSignedCertificate" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetWebSignedCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetWorkloadAlertSettingReply? SetWorkloadAlertSetting
        // GraphQL -> setWorkloadAlertSetting: SetWorkloadAlertSettingReply! (type)
        public static string SetWorkloadAlertSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setWorkloadAlertSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetWorkloadAlertSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetWorkloadAlertSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SetupAzureO365ExocomputeResp? SetupAzureO365Exocompute
        // GraphQL -> setupAzureO365Exocompute: SetupAzureO365ExocomputeResp! (type)
        public static string SetupAzureO365Exocompute(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ntenantId: $tenantId\nsubscriptionId: $subscriptionId\nexocomputeConfig: $exocomputeConfig\n)";
            return "setupAzureO365Exocompute" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetupAzureO365ExocomputeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SetupAzureO365ExocomputeResp() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? SetupCloudNativeSqlServerBackup
        // GraphQL -> setupCloudNativeSqlServerBackup: BatchAsyncJobStatus! (type)
        public static string SetupCloudNativeSqlServerBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setupCloudNativeSqlServerBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetupCloudNativeSqlServerBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DiskInfo? SetupDisk
        // GraphQL -> setupDisk: DiskInfo! (type)
        public static string SetupDisk(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "setupDisk" + args + "\n{\n" + fs + "}\n";
        }
        public static object SetupDiskFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DiskInfo() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartActiveDirectorySnapshotComparisonReply? StartActiveDirectorySnapshotComparison
        // GraphQL -> startActiveDirectorySnapshotComparison: StartActiveDirectorySnapshotComparisonReply! (type)
        public static string StartActiveDirectorySnapshotComparison(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startActiveDirectorySnapshotComparison" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartActiveDirectorySnapshotComparisonFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartActiveDirectorySnapshotComparisonReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartAwsExocomputeDisableJob
        // GraphQL -> startAwsExocomputeDisableJob: AsyncJobStatus! (type)
        public static string StartAwsExocomputeDisableJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startAwsExocomputeDisableJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartAwsExocomputeDisableJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartAwsNativeAccountDisableJob
        // GraphQL -> startAwsNativeAccountDisableJob: AsyncJobStatus! (type)
        public static string StartAwsNativeAccountDisableJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startAwsNativeAccountDisableJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartAwsNativeAccountDisableJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartAwsNativeEc2InstanceSnapshotsJob
        // GraphQL -> startAwsNativeEc2InstanceSnapshotsJob: BatchAsyncJobStatus! (type)
        public static string StartAwsNativeEc2InstanceSnapshotsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startAwsNativeEc2InstanceSnapshotsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartAwsNativeEc2InstanceSnapshotsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartAwsNativeRdsInstanceSnapshotsJob
        // GraphQL -> startAwsNativeRdsInstanceSnapshotsJob: BatchAsyncJobStatus! (type)
        public static string StartAwsNativeRdsInstanceSnapshotsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startAwsNativeRdsInstanceSnapshotsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartAwsNativeRdsInstanceSnapshotsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartAzureAdAppSetupReply? StartAzureAdAppSetup
        // GraphQL -> startAzureAdAppSetup: StartAzureAdAppSetupReply! (type)
        public static string StartAzureAdAppSetup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startAzureAdAppSetup" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartAzureAdAppSetupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartAzureAdAppSetupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartAzureAdAppUpdateReply? StartAzureAdAppUpdate
        // GraphQL -> startAzureAdAppUpdate: StartAzureAdAppUpdateReply! (type)
        public static string StartAzureAdAppUpdate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startAzureAdAppUpdate" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartAzureAdAppUpdateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartAzureAdAppUpdateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartAzureCloudAccountOauthReply? StartAzureCloudAccountOauth
        // GraphQL -> startAzureCloudAccountOauth: StartAzureCloudAccountOauthReply! (type)
        public static string StartAzureCloudAccountOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startAzureCloudAccountOauth" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartAzureCloudAccountOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartAzureCloudAccountOauthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartBulkThreatHuntReply? StartBulkThreatHunt
        // GraphQL -> startBulkThreatHunt: StartBulkThreatHuntReply! (type)
        public static string StartBulkThreatHunt(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startBulkThreatHunt" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartBulkThreatHuntFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartBulkThreatHuntReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartCloudNativeSnapshotsIndexJob
        // GraphQL -> startCloudNativeSnapshotsIndexJob: BatchAsyncJobStatus! (type)
        public static string StartCloudNativeSnapshotsIndexJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startCloudNativeSnapshotsIndexJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartCloudNativeSnapshotsIndexJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartClusterReportMigrationJobReply? StartClusterReportMigrationJob
        // GraphQL -> startClusterReportMigrationJob: StartClusterReportMigrationJobReply! (type)
        public static string StartClusterReportMigrationJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startClusterReportMigrationJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartClusterReportMigrationJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartClusterReportMigrationJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartCrawlReply? StartCrawl
        // GraphQL -> startCrawl: StartCrawlReply! (type)
        public static string StartCrawl(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nname: $name\nresources: $resources\nanalyzerGroups: $analyzerGroups\nextWhiteList: $extWhiteList\ndataCategoryIds: $dataCategoryIds\n)";
            return "startCrawl" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartCrawlFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartCrawlReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartCreateAwsNativeEbsVolumeSnapshotsJob
        // GraphQL -> startCreateAwsNativeEbsVolumeSnapshotsJob: BatchAsyncJobStatus! (type)
        public static string StartCreateAwsNativeEbsVolumeSnapshotsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startCreateAwsNativeEbsVolumeSnapshotsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartCreateAwsNativeEbsVolumeSnapshotsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartCreateAzureNativeManagedDiskSnapshotsJob
        // GraphQL -> startCreateAzureNativeManagedDiskSnapshotsJob: BatchAsyncJobStatus! (type)
        public static string StartCreateAzureNativeManagedDiskSnapshotsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startCreateAzureNativeManagedDiskSnapshotsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartCreateAzureNativeManagedDiskSnapshotsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartCreateAzureNativeVirtualMachineSnapshotsJob
        // GraphQL -> startCreateAzureNativeVirtualMachineSnapshotsJob: BatchAsyncJobStatus! (type)
        public static string StartCreateAzureNativeVirtualMachineSnapshotsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startCreateAzureNativeVirtualMachineSnapshotsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartCreateAzureNativeVirtualMachineSnapshotsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartDisableAzureCloudAccountJob
        // GraphQL -> startDisableAzureCloudAccountJob: BatchAsyncJobStatus! (type)
        public static string StartDisableAzureCloudAccountJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startDisableAzureCloudAccountJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartDisableAzureCloudAccountJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartDisableAzureNativeSubscriptionProtectionJob
        // GraphQL -> startDisableAzureNativeSubscriptionProtectionJob: AsyncJobStatus! (type)
        public static string StartDisableAzureNativeSubscriptionProtectionJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startDisableAzureNativeSubscriptionProtectionJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartDisableAzureNativeSubscriptionProtectionJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<DownloadPackageReplyWithUuid>? StartDownloadPackageBatchJob
        // GraphQL -> startDownloadPackageBatchJob: [DownloadPackageReplyWithUuid!]! (type)
        public static string StartDownloadPackageBatchJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nlistClusterUuid: $listClusterUuid\ndownloadVersion: $downloadVersion\npackageUrl: $packageUrl\nmd5checksum: $md5checksum\nsize: $size\n)";
            return "startDownloadPackageBatchJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartDownloadPackageBatchJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<DownloadPackageReplyWithUuid>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartEc2InstanceSnapshotExportJob
        // GraphQL -> startEc2InstanceSnapshotExportJob: AsyncJobStatus! (type)
        public static string StartEc2InstanceSnapshotExportJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startEc2InstanceSnapshotExportJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartEc2InstanceSnapshotExportJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartExportAwsNativeEbsVolumeSnapshotJob
        // GraphQL -> startExportAwsNativeEbsVolumeSnapshotJob: AsyncJobStatus! (type)
        public static string StartExportAwsNativeEbsVolumeSnapshotJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startExportAwsNativeEbsVolumeSnapshotJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartExportAwsNativeEbsVolumeSnapshotJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? StartExportAzureLocalVirtualMachineJob
        // GraphQL -> startExportAzureLocalVirtualMachineJob: AsyncRequestStatus! (type)
        public static string StartExportAzureLocalVirtualMachineJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startExportAzureLocalVirtualMachineJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartExportAzureLocalVirtualMachineJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartExportAzureNativeManagedDiskJob
        // GraphQL -> startExportAzureNativeManagedDiskJob: AsyncJobStatus! (type)
        public static string StartExportAzureNativeManagedDiskJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startExportAzureNativeManagedDiskJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartExportAzureNativeManagedDiskJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartExportAzureNativeVirtualMachineJob
        // GraphQL -> startExportAzureNativeVirtualMachineJob: AsyncJobStatus! (type)
        public static string StartExportAzureNativeVirtualMachineJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startExportAzureNativeVirtualMachineJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartExportAzureNativeVirtualMachineJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartExportAzureSqlDatabaseDbJob
        // GraphQL -> startExportAzureSqlDatabaseDbJob: AsyncJobStatus! (type)
        public static string StartExportAzureSqlDatabaseDbJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startExportAzureSqlDatabaseDbJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartExportAzureSqlDatabaseDbJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartExportAzureSqlManagedInstanceDbJob
        // GraphQL -> startExportAzureSqlManagedInstanceDbJob: AsyncJobStatus! (type)
        public static string StartExportAzureSqlManagedInstanceDbJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startExportAzureSqlManagedInstanceDbJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartExportAzureSqlManagedInstanceDbJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartExportRdsInstanceJob
        // GraphQL -> startExportRdsInstanceJob: AsyncJobStatus! (type)
        public static string StartExportRdsInstanceJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startExportRdsInstanceJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartExportRdsInstanceJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartGitHubAppSetupReply? StartGitHubAppSetup
        // GraphQL -> startGitHubAppSetup: StartGitHubAppSetupReply! (type)
        public static string StartGitHubAppSetup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startGitHubAppSetup" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartGitHubAppSetupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartGitHubAppSetupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartInPlaceDataMaskingReply? StartInPlaceDataMasking
        // GraphQL -> startInPlaceDataMasking: StartInPlaceDataMaskingReply! (type)
        public static string StartInPlaceDataMasking(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startInPlaceDataMasking" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartInPlaceDataMaskingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartInPlaceDataMaskingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? StartK8sDiagnosticsJob
        // GraphQL -> startK8sDiagnosticsJob: AsyncRequestStatus! (type)
        public static string StartK8sDiagnosticsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startK8sDiagnosticsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartK8sDiagnosticsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? StartK8sVmMountJob
        // GraphQL -> startK8sVmMountJob: AsyncRequestStatus! (type)
        public static string StartK8sVmMountJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startK8sVmMountJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartK8sVmMountJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? StartMssqlLogShippingApplyLogsJob
        // GraphQL -> startMssqlLogShippingApplyLogsJob: AsyncRequestStatus! (type)
        public static string StartMssqlLogShippingApplyLogsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startMssqlLogShippingApplyLogsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartMssqlLogShippingApplyLogsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> PrechecksJobReply? StartPeriodicUpgradePrechecksOnDemandJob
        // GraphQL -> startPeriodicUpgradePrechecksOnDemandJob: PrechecksJobReply! (type)
        public static string StartPeriodicUpgradePrechecksOnDemandJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nclusterUuid: $clusterUuid\n)";
            return "startPeriodicUpgradePrechecksOnDemandJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartPeriodicUpgradePrechecksOnDemandJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new PrechecksJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartRecoverAzureNativeStorageAccountJob
        // GraphQL -> startRecoverAzureNativeStorageAccountJob: AsyncJobStatus! (type)
        public static string StartRecoverAzureNativeStorageAccountJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRecoverAzureNativeStorageAccountJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRecoverAzureNativeStorageAccountJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartRecoverDynamoDbSnapshotJob
        // GraphQL -> startRecoverDynamoDbSnapshotJob: AsyncJobStatus! (type)
        public static string StartRecoverDynamoDbSnapshotJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRecoverDynamoDbSnapshotJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRecoverDynamoDbSnapshotJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartRecoverS3SnapshotJob
        // GraphQL -> startRecoverS3SnapshotJob: AsyncJobStatus! (type)
        public static string StartRecoverS3SnapshotJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRecoverS3SnapshotJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRecoverS3SnapshotJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartRecoveryReply? StartRecovery
        // GraphQL -> startRecovery: StartRecoveryReply! (type)
        public static string StartRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartRecoveryReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartRefreshAwsNativeAccountsJob
        // GraphQL -> startRefreshAwsNativeAccountsJob: BatchAsyncJobStatus! (type)
        public static string StartRefreshAwsNativeAccountsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRefreshAwsNativeAccountsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRefreshAwsNativeAccountsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartRefreshAzureLocalSubscriptionJobReply? StartRefreshAzureLocalSubscriptionJob
        // GraphQL -> startRefreshAzureLocalSubscriptionJob: StartRefreshAzureLocalSubscriptionJobReply! (type)
        public static string StartRefreshAzureLocalSubscriptionJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRefreshAzureLocalSubscriptionJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRefreshAzureLocalSubscriptionJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartRefreshAzureLocalSubscriptionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? StartRefreshAzureNativeSubscriptionsJob
        // GraphQL -> startRefreshAzureNativeSubscriptionsJob: BatchAsyncJobStatus! (type)
        public static string StartRefreshAzureNativeSubscriptionsJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRefreshAzureNativeSubscriptionsJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRefreshAzureNativeSubscriptionsJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartRestoreAwsNativeEc2InstanceSnapshotJob
        // GraphQL -> startRestoreAwsNativeEc2InstanceSnapshotJob: AsyncJobStatus! (type)
        public static string StartRestoreAwsNativeEc2InstanceSnapshotJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRestoreAwsNativeEc2InstanceSnapshotJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRestoreAwsNativeEc2InstanceSnapshotJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? StartRestoreAzureNativeVirtualMachineJob
        // GraphQL -> startRestoreAzureNativeVirtualMachineJob: AsyncJobStatus! (type)
        public static string StartRestoreAzureNativeVirtualMachineJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRestoreAzureNativeVirtualMachineJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRestoreAzureNativeVirtualMachineJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartRscpPackageDownloadReply? StartRscpPackageDownload
        // GraphQL -> startRscpPackageDownload: StartRscpPackageDownloadReply! (type)
        public static string StartRscpPackageDownload(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRscpPackageDownload" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRscpPackageDownloadFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartRscpPackageDownloadReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartRscpUpgradeReply? StartRscpUpgrade
        // GraphQL -> startRscpUpgrade: StartRscpUpgradeReply! (type)
        public static string StartRscpUpgrade(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startRscpUpgrade" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartRscpUpgradeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartRscpUpgradeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartSalesforceArchivalJobReply? StartSalesforceArchivalJob
        // GraphQL -> startSalesforceArchivalJob: StartSalesforceArchivalJobReply! (type)
        public static string StartSalesforceArchivalJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startSalesforceArchivalJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartSalesforceArchivalJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartSalesforceArchivalJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartSalesforceObjectsUnarchiveReply? StartSalesforceObjectsUnarchive
        // GraphQL -> startSalesforceObjectsUnarchive: StartSalesforceObjectsUnarchiveReply! (type)
        public static string StartSalesforceObjectsUnarchive(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startSalesforceObjectsUnarchive" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartSalesforceObjectsUnarchiveFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartSalesforceObjectsUnarchiveReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartSalesforcePermissionAssessmentReply? StartSalesforcePermissionAssessment
        // GraphQL -> startSalesforcePermissionAssessment: StartSalesforcePermissionAssessmentReply! (type)
        public static string StartSalesforcePermissionAssessment(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startSalesforcePermissionAssessment" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartSalesforcePermissionAssessmentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartSalesforcePermissionAssessmentReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartThreatHuntReply? StartThreatHunt
        // GraphQL -> startThreatHunt: StartThreatHuntReply! (type)
        public static string StartThreatHunt(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startThreatHunt" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartThreatHuntFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartThreatHuntReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartThreatHuntV2Reply? StartThreatHuntV2
        // GraphQL -> startThreatHuntV2: StartThreatHuntV2Reply! (type)
        public static string StartThreatHuntV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startThreatHuntV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartThreatHuntV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartThreatHuntV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> StartTurboThreatHuntReply? StartTurboThreatHunt
        // GraphQL -> startTurboThreatHunt: StartTurboThreatHuntReply! (type)
        public static string StartTurboThreatHunt(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startTurboThreatHunt" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartTurboThreatHuntFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new StartTurboThreatHuntReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> List<UpgradeJobReplyWithUuid>? StartUpgradeBatchJob
        // GraphQL -> startUpgradeBatchJob: [UpgradeJobReplyWithUuid!]! (type)
        public static string StartUpgradeBatchJob(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nlistClusterUuid: $listClusterUuid\nmode: $mode\naction: $action\nversion: $version\ncontext_tag: $context_tag\n)";
            return "startUpgradeBatchJob" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartUpgradeBatchJobFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new List<UpgradeJobReplyWithUuid>() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? StartVolumeGroupMount
        // GraphQL -> startVolumeGroupMount: AsyncRequestStatus! (type)
        public static string StartVolumeGroupMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "startVolumeGroupMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object StartVolumeGroupMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> SupportPortalLoginReply? SupportPortalLogin
        // GraphQL -> supportPortalLogin: SupportPortalLoginReply! (type)
        public static string SupportPortalLogin(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "supportPortalLogin" + args + "\n{\n" + fs + "}\n";
        }
        public static object SupportPortalLoginFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new SupportPortalLoginReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? TakeCloudDirectSnapshot
        // GraphQL -> takeCloudDirectSnapshot: BatchAsyncRequestStatus! (type)
        public static string TakeCloudDirectSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeCloudDirectSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeCloudDirectSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? TakeManagedVolumeOnDemandSnapshot
        // GraphQL -> takeManagedVolumeOnDemandSnapshot: AsyncRequestStatus! (type)
        public static string TakeManagedVolumeOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeManagedVolumeOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeManagedVolumeOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? TakeMssqlLogBackup
        // GraphQL -> takeMssqlLogBackup: AsyncRequestStatus! (type)
        public static string TakeMssqlLogBackup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeMssqlLogBackup" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeMssqlLogBackupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? TakeOktaOnDemandSnapshot
        // GraphQL -> takeOktaOnDemandSnapshot: BatchAsyncJobStatus! (type)
        public static string TakeOktaOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ntenandIds: $tenandIds\nslaId: $slaId\n)";
            return "takeOktaOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeOktaOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? TakeOnDemandOracleDatabaseSnapshot
        // GraphQL -> takeOnDemandOracleDatabaseSnapshot: AsyncRequestStatus! (type)
        public static string TakeOnDemandOracleDatabaseSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeOnDemandOracleDatabaseSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeOnDemandOracleDatabaseSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? TakeOnDemandOracleLogSnapshot
        // GraphQL -> takeOnDemandOracleLogSnapshot: AsyncRequestStatus! (type)
        public static string TakeOnDemandOracleLogSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeOnDemandOracleLogSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeOnDemandOracleLogSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? TakeOnDemandPostgreSqlDbClusterSnapshot
        // GraphQL -> takeOnDemandPostgreSQLDbClusterSnapshot: AsyncRequestStatus! (type)
        public static string TakeOnDemandPostgreSqlDbClusterSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeOnDemandPostgreSQLDbClusterSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeOnDemandPostgreSqlDbClusterSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TakeOnDemandSaasSnapshotReply? TakeOnDemandSaasSnapshot
        // GraphQL -> takeOnDemandSaasSnapshot: TakeOnDemandSaasSnapshotReply! (type)
        public static string TakeOnDemandSaasSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeOnDemandSaasSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeOnDemandSaasSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TakeOnDemandSaasSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TakeOnDemandSnapshotReply? TakeOnDemandSnapshot
        // GraphQL -> takeOnDemandSnapshot: TakeOnDemandSnapshotReply! (type)
        public static string TakeOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TakeOnDemandSnapshotReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TakeOnDemandSnapshotSyncReply? TakeOnDemandSnapshotSync
        // GraphQL -> takeOnDemandSnapshotSync: TakeOnDemandSnapshotSyncReply! (type)
        public static string TakeOnDemandSnapshotSync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeOnDemandSnapshotSync" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeOnDemandSnapshotSyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TakeOnDemandSnapshotSyncReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncJobStatus? TakeSaasOnDemandSnapshot
        // GraphQL -> takeSaasOnDemandSnapshot: BatchAsyncJobStatus! (type)
        public static string TakeSaasOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "takeSaasOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object TakeSaasOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TerminateArchivalMigrationReply? TerminateArchivalMigration
        // GraphQL -> terminateArchivalMigration: TerminateArchivalMigrationReply! (type)
        public static string TerminateArchivalMigration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "terminateArchivalMigration" + args + "\n{\n" + fs + "}\n";
        }
        public static object TerminateArchivalMigrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TerminateArchivalMigrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TestExistingWebhookReply? TestExistingWebhook
        // GraphQL -> testExistingWebhook: TestExistingWebhookReply! (type)
        public static string TestExistingWebhook(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "testExistingWebhook" + args + "\n{\n" + fs + "}\n";
        }
        public static object TestExistingWebhookFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TestExistingWebhookReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TestSyslogExportRuleReply? TestSyslogExportRule
        // GraphQL -> testSyslogExportRule: TestSyslogExportRuleReply! (type)
        public static string TestSyslogExportRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "testSyslogExportRule" + args + "\n{\n" + fs + "}\n";
        }
        public static object TestSyslogExportRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TestSyslogExportRuleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TriggerBliMigrationReply? TriggerBliMigration
        // GraphQL -> triggerBliMigration: TriggerBliMigrationReply! (type)
        public static string TriggerBliMigration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "triggerBliMigration" + args + "\n{\n" + fs + "}\n";
        }
        public static object TriggerBliMigrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TriggerBliMigrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? TriggerCloudComputeConnectivityCheck
        // GraphQL -> triggerCloudComputeConnectivityCheck: AsyncRequestStatus! (type)
        public static string TriggerCloudComputeConnectivityCheck(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "triggerCloudComputeConnectivityCheck" + args + "\n{\n" + fs + "}\n";
        }
        public static object TriggerCloudComputeConnectivityCheckFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TriggerExocomputeHealthCheckReply? TriggerExocomputeHealthCheck
        // GraphQL -> triggerExocomputeHealthCheck: TriggerExocomputeHealthCheckReply! (type)
        public static string TriggerExocomputeHealthCheck(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "triggerExocomputeHealthCheck" + args + "\n{\n" + fs + "}\n";
        }
        public static object TriggerExocomputeHealthCheckFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TriggerExocomputeHealthCheckReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TriggerRansomwareDetectionReply? TriggerRansomwareDetection
        // GraphQL -> triggerRansomwareDetection: TriggerRansomwareDetectionReply! (type)
        public static string TriggerRansomwareDetection(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "triggerRansomwareDetection" + args + "\n{\n" + fs + "}\n";
        }
        public static object TriggerRansomwareDetectionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TriggerRansomwareDetectionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UnassignCloudDirectCopyScheduleReply? UnassignCloudDirectCopySchedule
        // GraphQL -> unassignCloudDirectCopySchedule: UnassignCloudDirectCopyScheduleReply! (type)
        public static string UnassignCloudDirectCopySchedule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unassignCloudDirectCopySchedule" + args + "\n{\n" + fs + "}\n";
        }
        public static object UnassignCloudDirectCopyScheduleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UnassignCloudDirectCopyScheduleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? UnconfigureSapHanaRestore
        // GraphQL -> unconfigureSapHanaRestore: AsyncRequestStatus! (type)
        public static string UnconfigureSapHanaRestore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unconfigureSapHanaRestore" + args + "\n{\n" + fs + "}\n";
        }
        public static object UnconfigureSapHanaRestoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? UninstallIoFilter
        // GraphQL -> uninstallIoFilter: RequestSuccess! (type)
        public static string UninstallIoFilter(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "uninstallIoFilter" + args + "\n{\n" + fs + "}\n";
        }
        public static object UninstallIoFilterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UnmapAzureCloudAccountExocomputeSubscriptionReply? UnmapAzureCloudAccountExocomputeSubscription
        // GraphQL -> unmapAzureCloudAccountExocomputeSubscription: UnmapAzureCloudAccountExocomputeSubscriptionReply! (type)
        public static string UnmapAzureCloudAccountExocomputeSubscription(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unmapAzureCloudAccountExocomputeSubscription" + args + "\n{\n" + fs + "}\n";
        }
        public static object UnmapAzureCloudAccountExocomputeSubscriptionFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UnmapAzureCloudAccountExocomputeSubscriptionReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UnmapCloudAccountExocomputeAccountReply? UnmapCloudAccountExocomputeAccount
        // GraphQL -> unmapCloudAccountExocomputeAccount: UnmapCloudAccountExocomputeAccountReply! (type)
        public static string UnmapCloudAccountExocomputeAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "unmapCloudAccountExocomputeAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UnmapCloudAccountExocomputeAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UnmapCloudAccountExocomputeAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAgentCloudPoliciesReply? UpdateAgentCloudPolicies
        // GraphQL -> updateAgentCloudPolicies: UpdateAgentCloudPoliciesReply! (type)
        public static string UpdateAgentCloudPolicies(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAgentCloudPolicies" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAgentCloudPoliciesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAgentCloudPoliciesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AgentDeploymentSettings? UpdateAgentDeploymentSetting
        // GraphQL -> updateAgentDeploymentSetting: AgentDeploymentSettings! (type)
        public static string UpdateAgentDeploymentSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAgentDeploymentSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAgentDeploymentSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AgentDeploymentSettings() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAgentDeploymentSettingInBatchReply? UpdateAgentDeploymentSettingInBatch
        // GraphQL -> updateAgentDeploymentSettingInBatch: UpdateAgentDeploymentSettingInBatchReply! (type)
        public static string UpdateAgentDeploymentSettingInBatch(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAgentDeploymentSettingInBatch" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAgentDeploymentSettingInBatchFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAgentDeploymentSettingInBatchReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAgentDeploymentSettingInBatchNewReply? UpdateAgentDeploymentSettingInBatchNew
        // GraphQL -> updateAgentDeploymentSettingInBatchNew: UpdateAgentDeploymentSettingInBatchNewReply! (type)
        public static string UpdateAgentDeploymentSettingInBatchNew(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAgentDeploymentSettingInBatchNew" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAgentDeploymentSettingInBatchNewFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAgentDeploymentSettingInBatchNewReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAutoEnablePolicyClusterConfigReply? UpdateAutoEnablePolicyClusterConfig
        // GraphQL -> updateAutoEnablePolicyClusterConfig: UpdateAutoEnablePolicyClusterConfigReply! (type)
        public static string UpdateAutoEnablePolicyClusterConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAutoEnablePolicyClusterConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAutoEnablePolicyClusterConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAutoEnablePolicyClusterConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? UpdateAutomaticAwsTargetMapping
        // GraphQL -> updateAutomaticAwsTargetMapping: TargetMapping! (type)
        public static string UpdateAutomaticAwsTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAutomaticAwsTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAutomaticAwsTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? UpdateAutomaticAzureTargetMapping
        // GraphQL -> updateAutomaticAzureTargetMapping: TargetMapping! (type)
        public static string UpdateAutomaticAzureTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAutomaticAzureTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAutomaticAzureTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAwsCloudAccountFeatureReply? UpdateAwsCloudAccountFeature
        // GraphQL -> updateAwsCloudAccountFeature: UpdateAwsCloudAccountFeatureReply! (type)
        public static string UpdateAwsCloudAccountFeature(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAwsCloudAccountFeature" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAwsCloudAccountFeatureFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAwsCloudAccountFeatureReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAwsExocomputeConfigsReply? UpdateAwsExocomputeConfigs
        // GraphQL -> updateAwsExocomputeConfigs: UpdateAwsExocomputeConfigsReply! (type)
        public static string UpdateAwsExocomputeConfigs(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAwsExocomputeConfigs" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAwsExocomputeConfigsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAwsExocomputeConfigsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAzureCloudAccountReply? UpdateAzureCloudAccount
        // GraphQL -> updateAzureCloudAccount: UpdateAzureCloudAccountReply! (type)
        public static string UpdateAzureCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAzureCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAzureCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAzureCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateAzureClusterStorageAccountRedundancyReply? UpdateAzureClusterStorageAccountRedundancy
        // GraphQL -> updateAzureClusterStorageAccountRedundancy: UpdateAzureClusterStorageAccountRedundancyReply! (type)
        public static string UpdateAzureClusterStorageAccountRedundancy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateAzureClusterStorageAccountRedundancy" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateAzureClusterStorageAccountRedundancyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateAzureClusterStorageAccountRedundancyReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateBackupThrottleSettingReply? UpdateBackupThrottleSetting
        // GraphQL -> updateBackupThrottleSetting: UpdateBackupThrottleSettingReply! (type)
        public static string UpdateBackupThrottleSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateBackupThrottleSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateBackupThrottleSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateBackupThrottleSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateBadDiskLedStatusReply? UpdateBadDiskLedStatus
        // GraphQL -> updateBadDiskLedStatus: UpdateBadDiskLedStatusReply! (type)
        public static string UpdateBadDiskLedStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateBadDiskLedStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateBadDiskLedStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateBadDiskLedStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCdmUserReply? UpdateCdmUser
        // GraphQL -> updateCdmUser: UpdateCdmUserReply! (type)
        public static string UpdateCdmUser(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCdmUser" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCdmUserFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCdmUserReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCertificateHostReply? UpdateCertificateHost
        // GraphQL -> updateCertificateHost: UpdateCertificateHostReply! (type)
        public static string UpdateCertificateHost(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCertificateHost" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCertificateHostFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCertificateHostReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudDirectCopyScheduleReply? UpdateCloudDirectCopySchedule
        // GraphQL -> updateCloudDirectCopySchedule: UpdateCloudDirectCopyScheduleReply! (type)
        public static string UpdateCloudDirectCopySchedule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudDirectCopySchedule" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudDirectCopyScheduleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudDirectCopyScheduleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudDirectKerberosCredentialReply? UpdateCloudDirectKerberosCredential
        // GraphQL -> updateCloudDirectKerberosCredential: UpdateCloudDirectKerberosCredentialReply! (type)
        public static string UpdateCloudDirectKerberosCredential(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudDirectKerberosCredential" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudDirectKerberosCredentialFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudDirectKerberosCredentialReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeApplicationReply? UpdateCloudNativeApplication
        // GraphQL -> updateCloudNativeApplication: UpdateCloudNativeApplicationReply! (type)
        public static string UpdateCloudNativeApplication(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeApplication" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeApplicationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeApplicationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeAwsStorageSettingReply? UpdateCloudNativeAwsStorageSetting
        // GraphQL -> updateCloudNativeAwsStorageSetting: UpdateCloudNativeAwsStorageSettingReply! (type)
        public static string UpdateCloudNativeAwsStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeAwsStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeAwsStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeAwsStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeAzureStorageSettingReply? UpdateCloudNativeAzureStorageSetting
        // GraphQL -> updateCloudNativeAzureStorageSetting: UpdateCloudNativeAzureStorageSettingReply! (type)
        public static string UpdateCloudNativeAzureStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeAzureStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeAzureStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeAzureStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeCustomerSettingsReply? UpdateCloudNativeCustomerSettings
        // GraphQL -> updateCloudNativeCustomerSettings: UpdateCloudNativeCustomerSettingsReply! (type)
        public static string UpdateCloudNativeCustomerSettings(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeCustomerSettings" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeCustomerSettingsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeCustomerSettingsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeGcpStorageSettingReply? UpdateCloudNativeGcpStorageSetting
        // GraphQL -> updateCloudNativeGcpStorageSetting: UpdateCloudNativeGcpStorageSettingReply! (type)
        public static string UpdateCloudNativeGcpStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeGcpStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeGcpStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeGcpStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeIndexingStatusReply? UpdateCloudNativeIndexingStatus
        // GraphQL -> updateCloudNativeIndexingStatus: UpdateCloudNativeIndexingStatusReply! (type)
        public static string UpdateCloudNativeIndexingStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeIndexingStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeIndexingStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeIndexingStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeRcvAwsStorageSettingReply? UpdateCloudNativeRcvAwsStorageSetting
        // GraphQL -> updateCloudNativeRcvAwsStorageSetting: UpdateCloudNativeRcvAwsStorageSettingReply! (type)
        public static string UpdateCloudNativeRcvAwsStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeRcvAwsStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeRcvAwsStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeRcvAwsStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeRcvAzureStorageSettingReply? UpdateCloudNativeRcvAzureStorageSetting
        // GraphQL -> updateCloudNativeRcvAzureStorageSetting: UpdateCloudNativeRcvAzureStorageSettingReply! (type)
        public static string UpdateCloudNativeRcvAzureStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeRcvAzureStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeRcvAzureStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeRcvAzureStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCloudNativeRcvGcpStorageSettingReply? UpdateCloudNativeRcvGcpStorageSetting
        // GraphQL -> updateCloudNativeRcvGcpStorageSetting: UpdateCloudNativeRcvGcpStorageSettingReply! (type)
        public static string UpdateCloudNativeRcvGcpStorageSetting(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCloudNativeRcvGcpStorageSetting" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCloudNativeRcvGcpStorageSettingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCloudNativeRcvGcpStorageSettingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateClusterDefaultAddressReply? UpdateClusterDefaultAddress
        // GraphQL -> updateClusterDefaultAddress: UpdateClusterDefaultAddressReply! (type)
        public static string UpdateClusterDefaultAddress(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateClusterDefaultAddress" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateClusterDefaultAddressFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateClusterDefaultAddressReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? UpdateClusterNtpServers
        // GraphQL -> updateClusterNtpServers: ResponseSuccess! (type)
        public static string UpdateClusterNtpServers(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateClusterNtpServers" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateClusterNtpServersFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateClusterPauseStatusReply? UpdateClusterPauseStatus
        // GraphQL -> updateClusterPauseStatus: UpdateClusterPauseStatusReply! (type)
        public static string UpdateClusterPauseStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateClusterPauseStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateClusterPauseStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateClusterPauseStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateClusterSettingsReply? UpdateClusterSettings
        // GraphQL -> updateClusterSettings: UpdateClusterSettingsReply! (type)
        public static string UpdateClusterSettings(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateClusterSettings" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateClusterSettingsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateClusterSettingsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> Analyzer? UpdateCustomAnalyzer
        // GraphQL -> updateCustomAnalyzer: Analyzer! (type)
        public static string UpdateCustomAnalyzer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCustomAnalyzer" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCustomAnalyzerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new Analyzer() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCustomDataTypeReply? UpdateCustomDataType
        // GraphQL -> updateCustomDataType: UpdateCustomDataTypeReply! (type)
        public static string UpdateCustomDataType(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCustomDataType" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCustomDataTypeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCustomDataTypeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateCustomerAppPermissionsReply? UpdateCustomerAppPermissions
        // GraphQL -> updateCustomerAppPermissions: UpdateCustomerAppPermissionsReply! (type)
        public static string UpdateCustomerAppPermissions(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateCustomerAppPermissions" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateCustomerAppPermissionsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateCustomerAppPermissionsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> DbLogReportProperties? UpdateDatabaseLogReportingPropertiesForCluster
        // GraphQL -> updateDatabaseLogReportingPropertiesForCluster: DbLogReportProperties! (type)
        public static string UpdateDatabaseLogReportingPropertiesForCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateDatabaseLogReportingPropertiesForCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateDatabaseLogReportingPropertiesForClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new DbLogReportProperties() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateDestinationRoleForRcvMigrationReply? UpdateDestinationRoleForRcvMigration
        // GraphQL -> updateDestinationRoleForRcvMigration: UpdateDestinationRoleForRcvMigrationReply! (type)
        public static string UpdateDestinationRoleForRcvMigration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateDestinationRoleForRcvMigration" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateDestinationRoleForRcvMigrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateDestinationRoleForRcvMigrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateDistributionListDigestReply? UpdateDistributionListDigest
        // GraphQL -> updateDistributionListDigest: UpdateDistributionListDigestReply! (type)
        public static string UpdateDistributionListDigest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateDistributionListDigest" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateDistributionListDigestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateDistributionListDigestReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? UpdateDnsServersAndSearchDomains
        // GraphQL -> updateDnsServersAndSearchDomains: ResponseSuccess! (type)
        public static string UpdateDnsServersAndSearchDomains(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateDnsServersAndSearchDomains" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateDnsServersAndSearchDomainsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateDocumentTypeReply? UpdateDocumentType
        // GraphQL -> updateDocumentType: UpdateDocumentTypeReply! (type)
        public static string UpdateDocumentType(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateDocumentType" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateDocumentTypeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateDocumentTypeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateEncryptionKeyForRcvMigrationReply? UpdateEncryptionKeyForRcvMigration
        // GraphQL -> updateEncryptionKeyForRcvMigration: UpdateEncryptionKeyForRcvMigrationReply! (type)
        public static string UpdateEncryptionKeyForRcvMigration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateEncryptionKeyForRcvMigration" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateEncryptionKeyForRcvMigrationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateEncryptionKeyForRcvMigrationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateEventDigestReply? UpdateEventDigest
        // GraphQL -> updateEventDigest: UpdateEventDigestReply! (type)
        public static string UpdateEventDigest(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateEventDigest" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateEventDigestFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateEventDigestReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateFailoverClusterReply? UpdateFailoverCluster
        // GraphQL -> updateFailoverCluster: UpdateFailoverClusterReply! (type)
        public static string UpdateFailoverCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFailoverCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateFailoverClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateFailoverClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateFailoverClusterAppReply? UpdateFailoverClusterApp
        // GraphQL -> updateFailoverClusterApp: UpdateFailoverClusterAppReply! (type)
        public static string UpdateFailoverClusterApp(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFailoverClusterApp" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateFailoverClusterAppFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateFailoverClusterAppReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> FilesetDetail? UpdateFileset
        // GraphQL -> updateFileset: FilesetDetail! (type)
        public static string UpdateFileset(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFileset" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateFilesetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new FilesetDetail() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateFloatingIpsReply? UpdateFloatingIps
        // GraphQL -> updateFloatingIps: UpdateFloatingIpsReply! (type)
        public static string UpdateFloatingIps(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFloatingIps" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateFloatingIpsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateFloatingIpsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateFusionComputeMountReply? UpdateFusionComputeMount
        // GraphQL -> updateFusionComputeMount: UpdateFusionComputeMountReply! (type)
        public static string UpdateFusionComputeMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFusionComputeMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateFusionComputeMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateFusionComputeMountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateFusionComputeVrmReply? UpdateFusionComputeVrm
        // GraphQL -> updateFusionComputeVrm: UpdateFusionComputeVrmReply! (type)
        public static string UpdateFusionComputeVrm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateFusionComputeVrm" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateFusionComputeVrmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateFusionComputeVrmReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateGlobalCertificateReply? UpdateGlobalCertificate
        // GraphQL -> updateGlobalCertificate: UpdateGlobalCertificateReply! (type)
        public static string UpdateGlobalCertificate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateGlobalCertificate" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateGlobalCertificateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateGlobalCertificateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> GlobalSlaReply? UpdateGlobalSla
        // GraphQL -> updateGlobalSla: GlobalSlaReply! (type)
        public static string UpdateGlobalSla(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateGlobalSla" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateGlobalSlaFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new GlobalSlaReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateGuestCredentialReply? UpdateGuestCredential
        // GraphQL -> updateGuestCredential: UpdateGuestCredentialReply! (type)
        public static string UpdateGuestCredential(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateGuestCredential" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateGuestCredentialFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateGuestCredentialReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateHealthMonitorPolicyStatusReply? UpdateHealthMonitorPolicyStatus
        // GraphQL -> updateHealthMonitorPolicyStatus: UpdateHealthMonitorPolicyStatusReply! (type)
        public static string UpdateHealthMonitorPolicyStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateHealthMonitorPolicyStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateHealthMonitorPolicyStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateHealthMonitorPolicyStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateHypervVirtualMachineReply? UpdateHypervVirtualMachine
        // GraphQL -> updateHypervVirtualMachine: UpdateHypervVirtualMachineReply! (type)
        public static string UpdateHypervVirtualMachine(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateHypervVirtualMachine" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateHypervVirtualMachineFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateHypervVirtualMachineReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateHypervVirtualMachineSnapshotMountReply? UpdateHypervVirtualMachineSnapshotMount
        // GraphQL -> updateHypervVirtualMachineSnapshotMount: UpdateHypervVirtualMachineSnapshotMountReply! (type)
        public static string UpdateHypervVirtualMachineSnapshotMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateHypervVirtualMachineSnapshotMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateHypervVirtualMachineSnapshotMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateHypervVirtualMachineSnapshotMountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateImageClassificationConfigReply? UpdateImageClassificationConfig
        // GraphQL -> updateImageClassificationConfig: UpdateImageClassificationConfigReply! (type)
        public static string UpdateImageClassificationConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateImageClassificationConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateImageClassificationConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateImageClassificationConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateInsightStateReply? UpdateInsightState
        // GraphQL -> updateInsightState: UpdateInsightStateReply! (type)
        public static string UpdateInsightState(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateInsightState" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateInsightStateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateInsightStateReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? UpdateK8sCluster
        // GraphQL -> updateK8sCluster: ResponseSuccess! (type)
        public static string UpdateK8sCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateK8sCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateK8sClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? UpdateK8sProtectionSet
        // GraphQL -> updateK8sProtectionSet: ResponseSuccess! (type)
        public static string UpdateK8sProtectionSet(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateK8sProtectionSet" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateK8sProtectionSetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateKmipServerReply? UpdateKmipServer
        // GraphQL -> updateKmipServer: UpdateKmipServerReply! (type)
        public static string UpdateKmipServer(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateKmipServer" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateKmipServerFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateKmipServerReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> LambdaSettings? UpdateLambdaSettings
        // GraphQL -> updateLambdaSettings: LambdaSettings! (type)
        public static string UpdateLambdaSettings(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\nanomalyThreshold: $anomalyThreshold\nransomwareThreshold: $ransomwareThreshold\nisAnomalyAlertEnabled: $isAnomalyAlertEnabled\n)";
            return "updateLambdaSettings" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateLambdaSettingsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new LambdaSettings() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateLockoutConfigReply? UpdateLockoutConfig
        // GraphQL -> updateLockoutConfig: UpdateLockoutConfigReply! (type)
        public static string UpdateLockoutConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateLockoutConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateLockoutConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateLockoutConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> CcProvisionJobReply? UpdateManagedIdentitiesAsync
        // GraphQL -> updateManagedIdentitiesAsync: CcProvisionJobReply! (type)
        public static string UpdateManagedIdentitiesAsync(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateManagedIdentitiesAsync" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateManagedIdentitiesAsyncFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new CcProvisionJobReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateManagedVolumeReply? UpdateManagedVolume
        // GraphQL -> updateManagedVolume: UpdateManagedVolumeReply! (type)
        public static string UpdateManagedVolume(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateManagedVolume" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateManagedVolumeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateManagedVolumeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateManualKmsMappingReply? UpdateManualKmsMapping
        // GraphQL -> updateManualKmsMapping: UpdateManualKmsMappingReply! (type)
        public static string UpdateManualKmsMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateManualKmsMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateManualKmsMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateManualKmsMappingReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? UpdateManualTargetMapping
        // GraphQL -> updateManualTargetMapping: TargetMapping! (type)
        public static string UpdateManualTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateManualTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateManualTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateMssqlDefaultPropertiesReply? UpdateMssqlDefaultProperties
        // GraphQL -> updateMssqlDefaultProperties: UpdateMssqlDefaultPropertiesReply! (type)
        public static string UpdateMssqlDefaultProperties(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateMssqlDefaultProperties" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateMssqlDefaultPropertiesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateMssqlDefaultPropertiesReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateMssqlLogShippingConfigurationReply? UpdateMssqlLogShippingConfiguration
        // GraphQL -> updateMssqlLogShippingConfiguration: UpdateMssqlLogShippingConfigurationReply! (type)
        public static string UpdateMssqlLogShippingConfiguration(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateMssqlLogShippingConfiguration" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateMssqlLogShippingConfigurationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateMssqlLogShippingConfigurationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? UpdateMssqlLogShippingConfigurationV1
        // GraphQL -> updateMssqlLogShippingConfigurationV1: AsyncRequestStatus! (type)
        public static string UpdateMssqlLogShippingConfigurationV1(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateMssqlLogShippingConfigurationV1" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateMssqlLogShippingConfigurationV1FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateNasSystemReply? UpdateNasSystem
        // GraphQL -> updateNasSystem: UpdateNasSystemReply! (type)
        public static string UpdateNasSystem(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateNasSystem" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateNasSystemFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateNasSystemReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateNetworkThrottleReply? UpdateNetworkThrottle
        // GraphQL -> updateNetworkThrottle: UpdateNetworkThrottleReply! (type)
        public static string UpdateNetworkThrottle(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateNetworkThrottle" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateNetworkThrottleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateNetworkThrottleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateNutanixClusterReply? UpdateNutanixCluster
        // GraphQL -> updateNutanixCluster: UpdateNutanixClusterReply! (type)
        public static string UpdateNutanixCluster(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateNutanixCluster" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateNutanixClusterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateNutanixClusterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateNutanixPrismCentralReply? UpdateNutanixPrismCentral
        // GraphQL -> updateNutanixPrismCentral: UpdateNutanixPrismCentralReply! (type)
        public static string UpdateNutanixPrismCentral(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateNutanixPrismCentral" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateNutanixPrismCentralFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateNutanixPrismCentralReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> NutanixVmDetail? UpdateNutanixVm
        // GraphQL -> updateNutanixVm: NutanixVmDetail! (type)
        public static string UpdateNutanixVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateNutanixVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateNutanixVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new NutanixVmDetail() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateO365AppAuthStatusReply? UpdateO365AppAuthStatus
        // GraphQL -> updateO365AppAuthStatus: UpdateO365AppAuthStatusReply! (type)
        public static string UpdateO365AppAuthStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateO365AppAuthStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateO365AppAuthStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateO365AppAuthStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateO365OrgCustomNameReply? UpdateO365OrgCustomName
        // GraphQL -> updateO365OrgCustomName: UpdateO365OrgCustomNameReply! (type)
        public static string UpdateO365OrgCustomName(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateO365OrgCustomName" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateO365OrgCustomNameFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateO365OrgCustomNameReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateOktaOrganisationReply? UpdateOktaOrganisation
        // GraphQL -> updateOktaOrganisation: UpdateOktaOrganisationReply! (type)
        public static string UpdateOktaOrganisation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateOktaOrganisation" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateOktaOrganisationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateOktaOrganisationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> OracleDbDetail? UpdateOracleDataGuardGroup
        // GraphQL -> updateOracleDataGuardGroup: OracleDbDetail! (type)
        public static string UpdateOracleDataGuardGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateOracleDataGuardGroup" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateOracleDataGuardGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new OracleDbDetail() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateOrgReply? UpdateOrg
        // GraphQL -> updateOrg: UpdateOrgReply! (type)
        public static string UpdateOrg(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateOrg" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateOrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateOrgReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ClassificationPolicyDetail? UpdatePolicy
        // GraphQL -> updatePolicy: ClassificationPolicyDetail! (type)
        public static string UpdatePolicy(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updatePolicy" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdatePolicyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ClassificationPolicyDetail() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdatePredefinedDataTypeReply? UpdatePredefinedDataType
        // GraphQL -> updatePredefinedDataType: UpdatePredefinedDataTypeReply! (type)
        public static string UpdatePredefinedDataType(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updatePredefinedDataType" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdatePredefinedDataTypeFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdatePredefinedDataTypeReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> Cluster? UpdatePreviewerClusterConfig
        // GraphQL -> updatePreviewerClusterConfig: Cluster! (type)
        public static string UpdatePreviewerClusterConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\npreviewerClusterConfig: $previewerClusterConfig\n)";
            return "updatePreviewerClusterConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdatePreviewerClusterConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new Cluster() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateProxmoxEnvironmentReply? UpdateProxmoxEnvironment
        // GraphQL -> updateProxmoxEnvironment: UpdateProxmoxEnvironmentReply! (type)
        public static string UpdateProxmoxEnvironment(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateProxmoxEnvironment" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateProxmoxEnvironmentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateProxmoxEnvironmentReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateProxyConfigReply? UpdateProxyConfig
        // GraphQL -> updateProxyConfig: UpdateProxyConfigReply! (type)
        public static string UpdateProxyConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateProxyConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateProxyConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateProxyConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdatePureStorageProtectionGroupReply? UpdatePureStorageProtectionGroup
        // GraphQL -> updatePureStorageProtectionGroup: UpdatePureStorageProtectionGroupReply! (type)
        public static string UpdatePureStorageProtectionGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updatePureStorageProtectionGroup" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdatePureStorageProtectionGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdatePureStorageProtectionGroupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdatePureStorageProtectionGroupQuiesceTargetsReply? UpdatePureStorageProtectionGroupQuiesceTargets
        // GraphQL -> updatePureStorageProtectionGroupQuiesceTargets: UpdatePureStorageProtectionGroupQuiesceTargetsReply! (type)
        public static string UpdatePureStorageProtectionGroupQuiesceTargets(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updatePureStorageProtectionGroupQuiesceTargets" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdatePureStorageProtectionGroupQuiesceTargetsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdatePureStorageProtectionGroupQuiesceTargetsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdatePureStorageProtectionGroupVolumeExclusionsReply? UpdatePureStorageProtectionGroupVolumeExclusions
        // GraphQL -> updatePureStorageProtectionGroupVolumeExclusions: UpdatePureStorageProtectionGroupVolumeExclusionsReply! (type)
        public static string UpdatePureStorageProtectionGroupVolumeExclusions(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updatePureStorageProtectionGroupVolumeExclusions" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdatePureStorageProtectionGroupVolumeExclusionsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdatePureStorageProtectionGroupVolumeExclusionsReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> TargetMapping? UpdateRcsAutomaticTargetMapping
        // GraphQL -> updateRcsAutomaticTargetMapping: TargetMapping! (type)
        public static string UpdateRcsAutomaticTargetMapping(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateRcsAutomaticTargetMapping" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateRcsAutomaticTargetMappingFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new TargetMapping() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateRcvPrivateEndpointReply? UpdateRcvPrivateEndpoint
        // GraphQL -> updateRcvPrivateEndpoint: UpdateRcvPrivateEndpointReply! (type)
        public static string UpdateRcvPrivateEndpoint(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateRcvPrivateEndpoint" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateRcvPrivateEndpointFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateRcvPrivateEndpointReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateRecoveryPlanV2Reply? UpdateRecoveryPlanV2
        // GraphQL -> updateRecoveryPlanV2: UpdateRecoveryPlanV2Reply! (type)
        public static string UpdateRecoveryPlanV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateRecoveryPlanV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateRecoveryPlanV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateRecoveryPlanV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ResponseSuccess? UpdateReplicationNetworkThrottleBypass
        // GraphQL -> updateReplicationNetworkThrottleBypass: ResponseSuccess! (type)
        public static string UpdateReplicationNetworkThrottleBypass(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateReplicationNetworkThrottleBypass" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateReplicationNetworkThrottleBypassFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ResponseSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateScheduledReportReply? UpdateScheduledReport
        // GraphQL -> updateScheduledReport: UpdateScheduledReportReply! (type)
        public static string UpdateScheduledReport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateScheduledReport" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateScheduledReportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateScheduledReportReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateServiceAccountReply? UpdateServiceAccount
        // GraphQL -> updateServiceAccount: UpdateServiceAccountReply! (type)
        public static string UpdateServiceAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateServiceAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateServiceAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateServiceAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateSlasForMigrationToRcvTargetReply? UpdateSlasForMigrationToRcvTarget
        // GraphQL -> updateSlasForMigrationToRcvTarget: UpdateSlasForMigrationToRcvTargetReply! (type)
        public static string UpdateSlasForMigrationToRcvTarget(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateSlasForMigrationToRcvTarget" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateSlasForMigrationToRcvTargetFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateSlasForMigrationToRcvTargetReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateSmbDomainReply? UpdateSmbDomain
        // GraphQL -> updateSmbDomain: UpdateSmbDomainReply! (type)
        public static string UpdateSmbDomain(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateSmbDomain" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateSmbDomainFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateSmbDomainReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateSnmpConfigReply? UpdateSnmpConfig
        // GraphQL -> updateSnmpConfig: UpdateSnmpConfigReply! (type)
        public static string UpdateSnmpConfig(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateSnmpConfig" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateSnmpConfigFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateSnmpConfigReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateStorageArrayV1Reply? UpdateStorageArrayV1
        // GraphQL -> updateStorageArrayV1: UpdateStorageArrayV1Reply! (type)
        public static string UpdateStorageArrayV1(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateStorageArrayV1" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateStorageArrayV1FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateStorageArrayV1Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateStorageArraysReply? UpdateStorageArrays
        // GraphQL -> updateStorageArrays: UpdateStorageArraysReply! (type)
        public static string UpdateStorageArrays(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateStorageArrays" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateStorageArraysFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateStorageArraysReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateSupportCaseReply? UpdateSupportCase
        // GraphQL -> updateSupportCase: UpdateSupportCaseReply! (type)
        public static string UpdateSupportCase(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateSupportCase" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateSupportCaseFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateSupportCaseReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateSyslogExportRuleReply? UpdateSyslogExportRule
        // GraphQL -> updateSyslogExportRule: UpdateSyslogExportRuleReply! (type)
        public static string UpdateSyslogExportRule(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateSyslogExportRule" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateSyslogExportRuleFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateSyslogExportRuleReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateTunnelStatusReply? UpdateTunnelStatus
        // GraphQL -> updateTunnelStatus: UpdateTunnelStatusReply! (type)
        public static string UpdateTunnelStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateTunnelStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateTunnelStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateTunnelStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateVcenterReply? UpdateVcenter
        // GraphQL -> updateVcenter: UpdateVcenterReply! (type)
        public static string UpdateVcenter(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVcenter" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVcenterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateVcenterReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? UpdateVcenterHotAddBandwidth
        // GraphQL -> updateVcenterHotAddBandwidth: RequestSuccess! (type)
        public static string UpdateVcenterHotAddBandwidth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVcenterHotAddBandwidth" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVcenterHotAddBandwidthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? UpdateVcenterHotAddNetwork
        // GraphQL -> updateVcenterHotAddNetwork: RequestSuccess! (type)
        public static string UpdateVcenterHotAddNetwork(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVcenterHotAddNetwork" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVcenterHotAddNetworkFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateVcenterV2Reply? UpdateVcenterV2
        // GraphQL -> updateVcenterV2: UpdateVcenterV2Reply! (type)
        public static string UpdateVcenterV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVcenterV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVcenterV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateVcenterV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateVolumeGroupReply? UpdateVolumeGroup
        // GraphQL -> updateVolumeGroup: UpdateVolumeGroupReply! (type)
        public static string UpdateVolumeGroup(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVolumeGroup" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVolumeGroupFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateVolumeGroupReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateVsphereAdvancedTagReply? UpdateVsphereAdvancedTag
        // GraphQL -> updateVsphereAdvancedTag: UpdateVsphereAdvancedTagReply! (type)
        public static string UpdateVsphereAdvancedTag(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVsphereAdvancedTag" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVsphereAdvancedTagFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateVsphereAdvancedTagReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? UpdateVsphereVm
        // GraphQL -> updateVsphereVm: RequestSuccess! (type)
        public static string UpdateVsphereVm(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVsphereVm" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVsphereVmFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? UpdateVsphereVmNew
        // GraphQL -> updateVsphereVmNew: RequestSuccess! (type)
        public static string UpdateVsphereVmNew(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateVsphereVmNew" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateVsphereVmNewFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateWebhookReply? UpdateWebhook
        // GraphQL -> updateWebhook: UpdateWebhookReply! (type)
        public static string UpdateWebhook(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateWebhook" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateWebhookFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateWebhookReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateWebhookStatusReply? UpdateWebhookStatus
        // GraphQL -> updateWebhookStatus: UpdateWebhookStatusReply! (type)
        public static string UpdateWebhookStatus(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateWebhookStatus" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateWebhookStatusFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateWebhookStatusReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpdateWebhookV2Reply? UpdateWebhookV2
        // GraphQL -> updateWebhookV2: UpdateWebhookV2Reply! (type)
        public static string UpdateWebhookV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "updateWebhookV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpdateWebhookV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpdateWebhookV2Reply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpgradeAzureCloudAccountReply? UpgradeAzureCloudAccount
        // GraphQL -> upgradeAzureCloudAccount: UpgradeAzureCloudAccountReply! (type)
        public static string UpgradeAzureCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeAzureCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpgradeAzureCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpgradeAzureCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpgradeAzureCloudAccountPermissionsWithoutOauthReply? UpgradeAzureCloudAccountPermissionsWithoutOauth
        // GraphQL -> upgradeAzureCloudAccountPermissionsWithoutOauth: UpgradeAzureCloudAccountPermissionsWithoutOauthReply! (type)
        public static string UpgradeAzureCloudAccountPermissionsWithoutOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeAzureCloudAccountPermissionsWithoutOauth" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpgradeAzureCloudAccountPermissionsWithoutOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpgradeAzureCloudAccountPermissionsWithoutOauthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpgradeAzureDevOpsCloudAccountReply? UpgradeAzureDevOpsCloudAccount
        // GraphQL -> upgradeAzureDevOpsCloudAccount: UpgradeAzureDevOpsCloudAccountReply! (type)
        public static string UpgradeAzureDevOpsCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeAzureDevOpsCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpgradeAzureDevOpsCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpgradeAzureDevOpsCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpgradeAzureDevOpsCloudAccountWithoutOauthReply? UpgradeAzureDevOpsCloudAccountWithoutOauth
        // GraphQL -> upgradeAzureDevOpsCloudAccountWithoutOauth: UpgradeAzureDevOpsCloudAccountWithoutOauthReply! (type)
        public static string UpgradeAzureDevOpsCloudAccountWithoutOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeAzureDevOpsCloudAccountWithoutOauth" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpgradeAzureDevOpsCloudAccountWithoutOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpgradeAzureDevOpsCloudAccountWithoutOauthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpgradeGcpCloudAccountPermissionsWithoutOauthReply? UpgradeGcpCloudAccountPermissionsWithoutOauth
        // GraphQL -> upgradeGcpCloudAccountPermissionsWithoutOauth: UpgradeGcpCloudAccountPermissionsWithoutOauthReply! (type)
        public static string UpgradeGcpCloudAccountPermissionsWithoutOauth(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeGcpCloudAccountPermissionsWithoutOauth" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpgradeGcpCloudAccountPermissionsWithoutOauthFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpgradeGcpCloudAccountPermissionsWithoutOauthReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? UpgradeIoFilter
        // GraphQL -> upgradeIoFilter: RequestSuccess! (type)
        public static string UpgradeIoFilter(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeIoFilter" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpgradeIoFilterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UpgradeSlasReply? UpgradeSlas
        // GraphQL -> upgradeSlas: UpgradeSlasReply! (type)
        public static string UpgradeSlas(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "upgradeSlas" + args + "\n{\n" + fs + "}\n";
        }
        public static object UpgradeSlasFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UpgradeSlasReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncJobStatus? UploadDatabaseSnapshotToBlobstore
        // GraphQL -> uploadDatabaseSnapshotToBlobstore: AsyncJobStatus! (type)
        public static string UploadDatabaseSnapshotToBlobstore(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "uploadDatabaseSnapshotToBlobstore" + args + "\n{\n" + fs + "}\n";
        }
        public static object UploadDatabaseSnapshotToBlobstoreFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncJobStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> UploadSnapshotOnDemandReply? UploadSnapshotOnDemand
        // GraphQL -> uploadSnapshotOnDemand: UploadSnapshotOnDemandReply! (type)
        public static string UploadSnapshotOnDemand(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "uploadSnapshotOnDemand" + args + "\n{\n" + fs + "}\n";
        }
        public static object UploadSnapshotOnDemandFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new UploadSnapshotOnDemandReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ValidateAndCreateAwsCloudAccountReply? ValidateAndCreateAwsCloudAccount
        // GraphQL -> validateAndCreateAwsCloudAccount: ValidateAndCreateAwsCloudAccountReply! (type)
        public static string ValidateAndCreateAwsCloudAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "validateAndCreateAwsCloudAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object ValidateAndCreateAwsCloudAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ValidateAndCreateAwsCloudAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ValidateAndCreateAwsOrganizationReply? ValidateAndCreateAwsOrganization
        // GraphQL -> validateAndCreateAwsOrganization: ValidateAndCreateAwsOrganizationReply! (type)
        public static string ValidateAndCreateAwsOrganization(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "validateAndCreateAwsOrganization" + args + "\n{\n" + fs + "}\n";
        }
        public static object ValidateAndCreateAwsOrganizationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ValidateAndCreateAwsOrganizationReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ValidateAndCreateOktaOrgResponse? ValidateAndCreateOktaOrg
        // GraphQL -> validateAndCreateOktaOrg: ValidateAndCreateOktaOrgResponse! (type)
        public static string ValidateAndCreateOktaOrg(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ndomain: $domain\nclientId: $clientId\nclientSecret: $clientSecret\n)";
            return "validateAndCreateOktaOrg" + args + "\n{\n" + fs + "}\n";
        }
        public static object ValidateAndCreateOktaOrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ValidateAndCreateOktaOrgResponse() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ValidateAndInitiateAwsOutpostAccountReply? ValidateAndInitiateAwsOutpostAccount
        // GraphQL -> validateAndInitiateAwsOutpostAccount: ValidateAndInitiateAwsOutpostAccountReply! (type)
        public static string ValidateAndInitiateAwsOutpostAccount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "validateAndInitiateAwsOutpostAccount" + args + "\n{\n" + fs + "}\n";
        }
        public static object ValidateAndInitiateAwsOutpostAccountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ValidateAndInitiateAwsOutpostAccountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ValidateAndSaveCustomerKmsInfoReply? ValidateAndSaveCustomerKmsInfo
        // GraphQL -> validateAndSaveCustomerKmsInfo: ValidateAndSaveCustomerKmsInfoReply! (type)
        public static string ValidateAndSaveCustomerKmsInfo(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "validateAndSaveCustomerKmsInfo" + args + "\n{\n" + fs + "}\n";
        }
        public static object ValidateAndSaveCustomerKmsInfoFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ValidateAndSaveCustomerKmsInfoReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> ValidateOracleAcoFileReply? ValidateOracleAcoFile
        // GraphQL -> validateOracleAcoFile: ValidateOracleAcoFileReply! (type)
        public static string ValidateOracleAcoFile(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "validateOracleAcoFile" + args + "\n{\n" + fs + "}\n";
        }
        public static object ValidateOracleAcoFileFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new ValidateOracleAcoFileReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? ValidateOracleDatabaseBackups
        // GraphQL -> validateOracleDatabaseBackups: AsyncRequestStatus! (type)
        public static string ValidateOracleDatabaseBackups(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "validateOracleDatabaseBackups" + args + "\n{\n" + fs + "}\n";
        }
        public static object ValidateOracleDatabaseBackupsFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VmMakePrimary
        // GraphQL -> vmMakePrimary: AsyncRequestStatus! (type)
        public static string VmMakePrimary(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vmMakePrimary" + args + "\n{\n" + fs + "}\n";
        }
        public static object VmMakePrimaryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VmwareDownloadSnapshotFromLocation
        // GraphQL -> vmwareDownloadSnapshotFromLocation: AsyncRequestStatus! (type)
        public static string VmwareDownloadSnapshotFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vmwareDownloadSnapshotFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object VmwareDownloadSnapshotFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? VsphereBulkOnDemandSnapshot
        // GraphQL -> vsphereBulkOnDemandSnapshot: BatchAsyncRequestStatus! (type)
        public static string VsphereBulkOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereBulkOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereBulkOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereDeleteVcenter
        // GraphQL -> vsphereDeleteVcenter: AsyncRequestStatus! (type)
        public static string VsphereDeleteVcenter(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereDeleteVcenter" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereDeleteVcenterFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereExportSnapshotToStandaloneHostV2
        // GraphQL -> vsphereExportSnapshotToStandaloneHostV2: AsyncRequestStatus! (type)
        public static string VsphereExportSnapshotToStandaloneHostV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereExportSnapshotToStandaloneHostV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereExportSnapshotToStandaloneHostV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereOnDemandSnapshot
        // GraphQL -> vsphereOnDemandSnapshot: AsyncRequestStatus! (type)
        public static string VsphereOnDemandSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereOnDemandSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereOnDemandSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereSnapshotConsistency
        // GraphQL -> vsphereSnapshotConsistency: AsyncRequestStatus! (type)
        public static string VsphereSnapshotConsistency(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereSnapshotConsistency" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereSnapshotConsistencyFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereSnapshotDownloadFilesFromLocation
        // GraphQL -> vsphereSnapshotDownloadFilesFromLocation: AsyncRequestStatus! (type)
        public static string VsphereSnapshotDownloadFilesFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereSnapshotDownloadFilesFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereSnapshotDownloadFilesFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereSnapshotRestoreFilesFromLocation
        // GraphQL -> vsphereSnapshotRestoreFilesFromLocation: AsyncRequestStatus! (type)
        public static string VsphereSnapshotRestoreFilesFromLocation(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereSnapshotRestoreFilesFromLocation" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereSnapshotRestoreFilesFromLocationFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? VsphereVmBatchExport
        // GraphQL -> vsphereVmBatchExport: BatchAsyncRequestStatus! (type)
        public static string VsphereVmBatchExport(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmBatchExport" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmBatchExportFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? VsphereVmBatchExportV3
        // GraphQL -> vsphereVmBatchExportV3: BatchAsyncRequestStatus! (type)
        public static string VsphereVmBatchExportV3(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmBatchExportV3" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmBatchExportV3FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? VsphereVmBatchInPlaceRecovery
        // GraphQL -> vsphereVmBatchInPlaceRecovery: BatchAsyncRequestStatus! (type)
        public static string VsphereVmBatchInPlaceRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmBatchInPlaceRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmBatchInPlaceRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmDownloadSnapshot
        // GraphQL -> vsphereVmDownloadSnapshot: AsyncRequestStatus! (type)
        public static string VsphereVmDownloadSnapshot(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmDownloadSnapshot" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmDownloadSnapshotFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmDownloadSnapshotFiles
        // GraphQL -> vsphereVmDownloadSnapshotFiles: AsyncRequestStatus! (type)
        public static string VsphereVmDownloadSnapshotFiles(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmDownloadSnapshotFiles" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmDownloadSnapshotFilesFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmExportSnapshotV2
        // GraphQL -> vsphereVmExportSnapshotV2: AsyncRequestStatus! (type)
        public static string VsphereVmExportSnapshotV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmExportSnapshotV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmExportSnapshotV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmExportSnapshotV3
        // GraphQL -> vsphereVmExportSnapshotV3: AsyncRequestStatus! (type)
        public static string VsphereVmExportSnapshotV3(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmExportSnapshotV3" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmExportSnapshotV3FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmExportSnapshotWithDownloadFromCloud
        // GraphQL -> vsphereVmExportSnapshotWithDownloadFromCloud: AsyncRequestStatus! (type)
        public static string VsphereVmExportSnapshotWithDownloadFromCloud(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmExportSnapshotWithDownloadFromCloud" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmExportSnapshotWithDownloadFromCloudFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? VsphereVmInitiateBatchInstantRecovery
        // GraphQL -> vsphereVmInitiateBatchInstantRecovery: BatchAsyncRequestStatus! (type)
        public static string VsphereVmInitiateBatchInstantRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmInitiateBatchInstantRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmInitiateBatchInstantRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> BatchAsyncRequestStatus? VsphereVmInitiateBatchLiveMountV2
        // GraphQL -> vsphereVmInitiateBatchLiveMountV2: BatchAsyncRequestStatus! (type)
        public static string VsphereVmInitiateBatchLiveMountV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmInitiateBatchLiveMountV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmInitiateBatchLiveMountV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new BatchAsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmInitiateDiskMount
        // GraphQL -> vsphereVmInitiateDiskMount: AsyncRequestStatus! (type)
        public static string VsphereVmInitiateDiskMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmInitiateDiskMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmInitiateDiskMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmInitiateInPlaceRecovery
        // GraphQL -> vsphereVmInitiateInPlaceRecovery: AsyncRequestStatus! (type)
        public static string VsphereVmInitiateInPlaceRecovery(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmInitiateInPlaceRecovery" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmInitiateInPlaceRecoveryFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmInitiateInstantRecoveryV2
        // GraphQL -> vsphereVmInitiateInstantRecoveryV2: AsyncRequestStatus! (type)
        public static string VsphereVmInitiateInstantRecoveryV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmInitiateInstantRecoveryV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmInitiateInstantRecoveryV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmInitiateLiveMountV2
        // GraphQL -> vsphereVmInitiateLiveMountV2: AsyncRequestStatus! (type)
        public static string VsphereVmInitiateLiveMountV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmInitiateLiveMountV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmInitiateLiveMountV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmMountRelocate
        // GraphQL -> vsphereVmMountRelocate: AsyncRequestStatus! (type)
        public static string VsphereVmMountRelocate(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmMountRelocate" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmMountRelocateFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmMountRelocateV2
        // GraphQL -> vsphereVmMountRelocateV2: AsyncRequestStatus! (type)
        public static string VsphereVmMountRelocateV2(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmMountRelocateV2" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmMountRelocateV2FieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> VsphereVmPowerOnOffLiveMountReply? VsphereVmPowerOnOffLiveMount
        // GraphQL -> vsphereVmPowerOnOffLiveMount: VsphereVmPowerOnOffLiveMountReply! (type)
        public static string VsphereVmPowerOnOffLiveMount(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmPowerOnOffLiveMount" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmPowerOnOffLiveMountFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new VsphereVmPowerOnOffLiveMountReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> AsyncRequestStatus? VsphereVmRecoverFilesNew
        // GraphQL -> vsphereVmRecoverFilesNew: AsyncRequestStatus! (type)
        public static string VsphereVmRecoverFilesNew(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmRecoverFilesNew" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmRecoverFilesNewFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new AsyncRequestStatus() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? VsphereVmRegisterAgent
        // GraphQL -> vsphereVmRegisterAgent: RequestSuccess! (type)
        public static string VsphereVmRegisterAgent(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmRegisterAgent" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmRegisterAgentFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> RequestSuccess? VsphereVmRegisterAgentWithOrg
        // GraphQL -> vsphereVmRegisterAgentWithOrg: RequestSuccess! (type)
        public static string VsphereVmRegisterAgentWithOrg(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "vsphereVmRegisterAgentWithOrg" + args + "\n{\n" + fs + "}\n";
        }
        public static object VsphereVmRegisterAgentWithOrgFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new RequestSuccess() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        //      C# -> WindowsRbsBulkInstallReply? WindowsRbsBulkInstall
        // GraphQL -> windowsRbsBulkInstall: WindowsRbsBulkInstallReply! (type)
        public static string WindowsRbsBulkInstall(object fsObj)
        {
            var fs = ReflectionUtils.GetObjFieldSpec(fsObj);
            string args = "\n(\ninput: $input\n)";
            return "windowsRbsBulkInstall" + args + "\n{\n" + fs + "}\n";
        }
        public static object WindowsRbsBulkInstallFieldSpec(AutofieldContext? ec=null)
        {
            if(ec==null) {
                ec = new AutofieldContext();
            }
            var fieldSpecObj = new WindowsRbsBulkInstallReply() ;
            fieldSpecObj.ApplyExploratoryFieldSpec(ec);
            return fieldSpecObj;
        }

        #endregion

    } // class Mutation
    #endregion
}