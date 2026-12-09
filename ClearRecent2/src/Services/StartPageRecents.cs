using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.VisualStudio.Settings;
using Microsoft.VisualStudio.Shell.CodeContainerManagement;
using System.Text;

namespace ClearRecent.Services
{
	internal class StartPageRecents
	{
		private readonly IServiceProvider serviceProvider;
		private readonly Files files;

		internal StartPageRecents( IServiceProvider serviceProvider )
		{
			this.serviceProvider = serviceProvider;
			files = new Files();
		}

		internal bool ProjectsFound() =>
			GetRecents( GetManager() ).Count > 0;

		internal void ClearAllProjects() => Clear( _ => true );
		internal void ClearMissingProjects() => Clear( files.Missing );

		private void Clear( Func<string, bool> shouldDelete )
		{
			var manager = GetManager();
			var recents = GetRecents( manager );

			if( recents.Count == 0 ) { return; }

			var registry = GetRegistry( manager );

			foreach( var path in recents ) {
				if( shouldDelete( path ) ) { registry.RemoveAsync( path ); }
			}
		}

		private ISettingsManager2 GetManager() =>
			serviceProvider.GetService( typeof( SVsSettingsPersistenceManager ) ) as ISettingsManager2;

		private IList<string> GetRecents( ISettingsManager2 manager )
		{
			if( manager == null ) {
				return new List<string>();
			}

			const string targetName = "CodeContainers.Offline";

			string exactMatch = manager
				.NamesStartingWith( targetName )
				.FirstOrDefault( name => string.Equals( name, targetName, StringComparison.Ordinal ) );

			if( exactMatch != null
				&& manager.TryGetValue<JArray>( exactMatch, out JArray array ) == GetValueResult.Success
				&& array != null ) {
				return array
					.Select( item => item["Key"]?.Value<string>() )
					.Where( key => !string.IsNullOrEmpty( key ) )
					.ToList();
			}

			return new List<string>();
		}

		private static CodeContainerRegistry GetRegistry( ISettingsManager2 manager ) =>
			new CodeContainerRegistry( manager );

		[Guid( "9b164e40-c3a2-4363-9bc5-eb4039def653" )]
		private class SVsSettingsPersistenceManager
		{
		}
	}
}
