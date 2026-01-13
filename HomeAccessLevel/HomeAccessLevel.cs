using FrooxEngine;
using HarmonyLib;
using ResoniteModLoader;
using SkyFrost.Base;

namespace HomeAccessLevel;

public class HomeAccessLevel : ResoniteMod {
	internal const string VERSION_CONSTANT = "1.0.0";
	public override string Name => "HomeAccessLevel";
	public override string Author => "Delta";
	public override string Version => VERSION_CONSTANT;
	public override string Link => "https://github.com/XDelta/HomeAccessLevel";

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<SessionAccessLevel> CloudHomeAccessLevel = new("CloudHomeAccessLevel", "Access level for your cloud home world when automatically opened.", () => SessionAccessLevel.Private);

	public override void OnEngineInit() {
		Harmony harmony = new("net.deltawolf.HomeAccessLevel");
		harmony.PatchAll();
	}

	[HarmonyPatch(typeof(Userspace), "GetHomeAccessLevel")]
	class Userspace_GetHomeAccessLevel_Patch {
		internal static bool Prefix(OwnerType type, ref SessionAccessLevel __result) {
			//Local Home
			if (type == OwnerType.Machine) {
				__result = SessionAccessLevel.Private;
				return false;
			}
			if (!Userspace.AnnounceHomeOnLAN) {
				__result = CloudHomeAccessLevel.Value;
				Debug($"Set cloud home access level to {__result}");
				return false;
			}
			__result = SessionAccessLevel.LAN;
			return false;
		}
	}
}
