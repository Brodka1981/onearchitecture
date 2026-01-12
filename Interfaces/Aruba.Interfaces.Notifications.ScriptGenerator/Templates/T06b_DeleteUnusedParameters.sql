<#@ template language="C#" inherits="Base" #>
<#@ import namespace="System.Linq" #>

<# 
string usedParameters;
if (ViewModel.CurrentNotification.Parameters.Any()) {
	usedParameters  = string.Join(", ", ViewModel.CurrentNotification.Parameters.Select(p => SQL(p.Name)));
} else {
	usedParameters = SQL("");
}
#>


PRINT ('/* == #06b_DeleteUnusedParameters# ========================================================== */');
DELETE FROM [Parameters] WHERE [NotificationID] = @NotificationID AND ([ParameterName] = '' OR [ParameterName] NOT IN (<#= usedParameters #>));


