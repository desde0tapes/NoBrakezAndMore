using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Reptile;
using UnityEngine;

namespace NoBrakezAndMore
{
    public enum WobbleTargetMode
    {
        Movestyles,
        Foot,
        Both
    }

    [BepInPlugin("com.desdezerotapes.nobrakezandmore", "NoBrakezAndMore", "1.4.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance;
        internal new static ManualLogSource Logger;

        // Configuration entries
        public static ConfigEntry<bool> MasterEnable;
        public static ConfigEntry<bool> NoBrakeAfterBoosting;

        // Turn strength entries
        public static ConfigEntry<bool> EnableTurnStrength;
        public static ConfigEntry<float> OnFootTurnStrength;
        public static ConfigEntry<float> InlineTurnStrength;
        public static ConfigEntry<float> SkateboardTurnStrength;
        public static ConfigEntry<float> BmxTurnStrength;

        // Drift turn multiplier entries
        public static ConfigEntry<float> OnFootDriftMultiplier;
        public static ConfigEntry<float> InlineDriftMultiplier;
        public static ConfigEntry<float> SkateboardDriftMultiplier;
        public static ConfigEntry<float> BmxDriftMultiplier;

        // Vanilla air turn entries
        public static ConfigEntry<bool> OnFootVanillaAirTurn;
        public static ConfigEntry<bool> InlineVanillaAirTurn;
        public static ConfigEntry<bool> SkateboardVanillaAirTurn;
        public static ConfigEntry<bool> BmxVanillaAirTurn;

        // Air slide turn entries
        public static ConfigEntry<bool> OnFootAirSlideToggle;
        public static ConfigEntry<float> OnFootAirSlideStrength;
        public static ConfigEntry<bool> InlineAirSlideToggle;
        public static ConfigEntry<float> InlineAirSlideStrength;
        public static ConfigEntry<bool> SkateboardAirSlideToggle;
        public static ConfigEntry<float> SkateboardAirSlideStrength;
        public static ConfigEntry<bool> BmxAirSlideToggle;
        public static ConfigEntry<float> BmxAirSlideStrength;

        // Wobble and hoverboard settings
        public static ConfigEntry<bool> WobbleMode;
        public static ConfigEntry<WobbleTargetMode> WobbleOnlyOn;
        public static ConfigEntry<bool> EnableSkateboardWobble;
        public static ConfigEntry<bool> EnableInlineWobble;
        public static ConfigEntry<bool> EnableBmxWobble;
        public static ConfigEntry<float> WobbleXSpeed;
        public static ConfigEntry<float> WobbleXIntensity;
        public static ConfigEntry<float> WobbleYSpeed;
        public static ConfigEntry<float> WobbleYIntensity;
        public static ConfigEntry<float> WobbleZSpeed;
        public static ConfigEntry<float> WobbleZIntensity;

        public static ConfigEntry<bool> NoGroundRotationMode;

        // On foot offset entries
        public static ConfigEntry<bool> EnableOnFootYOffset;
        public static ConfigEntry<float> OnFootYOffset;
        public static ConfigEntry<bool> OnFootYOffsetGrindBypass;

        // Skateboard offset entries
        public static ConfigEntry<bool> EnableSkateboardYOffset;
        public static ConfigEntry<float> SkateboardYOffset;
        public static ConfigEntry<bool> YOffsetGrindBypass;

        // BMX offset entries
        public static ConfigEntry<bool> EnableBmxYOffset;
        public static ConfigEntry<float> BmxYOffset;
        public static ConfigEntry<bool> BmxYOffsetGrindBypass;

        // Track previous offset and IK state so switching styles or unequipping cleans up properly
        private bool _wasOffsetApplied = false;
        private bool _originalFeetIK = true;

        private void Awake()
        {
            Instance = this;
            Logger = base.Logger;

            // General config
            MasterEnable = Config.Bind(
                "General",
                "Master Enable",
                true,
                "If disabled, all features of this mod will be ignored."
            );

            NoBrakeAfterBoosting = Config.Bind(
                "General",
                "No Brake After Boosting",
                true,
                "Eliminates the speed-degrading brake sequence after boosting."
            );

            // Turn strength config
            EnableTurnStrength = Config.Bind(
                "Turn Strength",
                "Enable Turn Strength Modifiers",
                true,
                "Master toggle for movestyle-specific turn velocity/strength multipliers."
            );

            OnFootTurnStrength = Config.Bind(
                "Turn Strength",
                "On Foot Turn Strength",
                1.0f,
                "Turn velocity multiplier for On Foot (lower = slower, wider turns)."
            );

            OnFootDriftMultiplier = Config.Bind(
                "Turn Strength",
                "On Foot Slide Turn Multiplier",
                1.0f,
                "Additional turn strength multiplier applied when sliding/drifting On Foot."
            );

            OnFootVanillaAirTurn = Config.Bind(
                "Turn Strength",
                "On Foot Vanilla Air Turn",
                false,
                "If enabled, disables turn strength modifiers while airborne On Foot for vanilla maneuverability."
            );

            OnFootAirSlideToggle = Config.Bind(
                "Turn Strength",
                "On Foot Air Slide Turn Control",
                false,
                "Enables custom turn strength when sliding while airborne On Foot."
            );

            OnFootAirSlideStrength = Config.Bind(
                "Turn Strength",
                "On Foot Air Slide Turn Strength",
                1.0f,
                "Turn strength multiplier when sliding while airborne On Foot."
            );

            InlineTurnStrength = Config.Bind(
                "Turn Strength",
                "Inline Turn Strength",
                1.0f,
                "Turn velocity multiplier for Inline Skates (lower = slower, wider turns)."
            );

            InlineDriftMultiplier = Config.Bind(
                "Turn Strength",
                "Inline Slide Turn Multiplier",
                1.0f,
                "Additional turn strength multiplier applied when sliding/drifting on Inline Skates."
            );

            InlineVanillaAirTurn = Config.Bind(
                "Turn Strength",
                "Inline Vanilla Air Turn",
                false,
                "If enabled, disables turn strength modifiers while airborne on Inline Skates for vanilla maneuverability."
            );

            InlineAirSlideToggle = Config.Bind(
                "Turn Strength",
                "Inline Air Slide Turn Control",
                false,
                "Enables custom turn strength when sliding while airborne on Inline Skates."
            );

            InlineAirSlideStrength = Config.Bind(
                "Turn Strength",
                "Inline Air Slide Turn Strength",
                1.0f,
                "Turn strength multiplier when sliding while airborne on Inline Skates."
            );

            SkateboardTurnStrength = Config.Bind(
                "Turn Strength",
                "Skateboard Turn Strength",
                1.0f,
                "Turn velocity multiplier for Skateboard (lower = slower, wider turns)."
            );

            SkateboardDriftMultiplier = Config.Bind(
                "Turn Strength",
                "Skateboard Slide Turn Multiplier",
                4.0f,
                "Additional turn strength multiplier applied when sliding/drifting on Skateboard."
            );

            SkateboardVanillaAirTurn = Config.Bind(
                "Turn Strength",
                "Skateboard Vanilla Air Turn",
                false,
                "If enabled, disables turn strength modifiers while airborne on Skateboard for vanilla maneuverability."
            );

            SkateboardAirSlideToggle = Config.Bind(
                "Turn Strength",
                "Skateboard Air Slide Turn Control",
                false,
                "Enables custom turn strength when sliding while airborne on Skateboard."
            );

            SkateboardAirSlideStrength = Config.Bind(
                "Turn Strength",
                "Skateboard Air Slide Turn Strength",
                1.0f,
                "Turn strength multiplier when sliding while airborne on Skateboard."
            );

            BmxTurnStrength = Config.Bind(
                "Turn Strength",
                "BMX Turn Strength",
                1.0f,
                "Turn velocity multiplier for BMX (lower = slower, wider turns)."
            );

            BmxDriftMultiplier = Config.Bind(
                "Turn Strength",
                "BMX Slide Turn Multiplier",
                1.0f,
                "Additional turn strength multiplier applied when sliding/drifting on BMX."
            );

            BmxVanillaAirTurn = Config.Bind(
                "Turn Strength",
                "BMX Vanilla Air Turn",
                false,
                "If enabled, disables turn strength modifiers while airborne on BMX for vanilla maneuverability."
            );

            BmxAirSlideToggle = Config.Bind(
                "Turn Strength",
                "BMX Air Slide Turn Control",
                false,
                "Enables custom turn strength when sliding while airborne on BMX."
            );

            BmxAirSlideStrength = Config.Bind(
                "Turn Strength",
                "BMX Air Slide Turn Strength",
                1.0f,
                "Turn strength multiplier when sliding while airborne on BMX."
            );

            // Fun config
            WobbleMode = Config.Bind(
                "Fun",
                "Wobble Mode",
                false,
                "Mimics a floating hoverboard wobble effect according to the selected target mode and movestyle toggles."
            );
            WobbleOnlyOn = Config.Bind(
                "Fun",
                "Only on",
                WobbleTargetMode.Movestyles,
                "Controls whether wobble applies only to riding Movestyles, only on Foot, or to Both."
            );
            EnableSkateboardWobble = Config.Bind(
                "Fun",
                "Enable Skateboard Wobble",
                true,
                "Allows wobble on the Skateboard when Movestyles or Both is selected in 'Only on'."
            );
            EnableInlineWobble = Config.Bind(
                "Fun",
                "Enable Inline Wobble",
                true,
                "Allows wobble on Inline Skates when Movestyles or Both is selected in 'Only on'."
            );
            EnableBmxWobble = Config.Bind(
                "Fun",
                "Enable BMX Wobble",
                true,
                "Allows wobble on the BMX when Movestyles or Both is selected in 'Only on'."
            );
            WobbleXSpeed = Config.Bind(
                "Fun",
                "Wobble X Speed",
                1.4f,
                "Speed of the X axis wobble loop."
            );
            WobbleXIntensity = Config.Bind(
                "Fun",
                "Wobble X Intensity",
                0.05f,
                "Intensity of the X axis wobble movement."
            );
            WobbleYSpeed = Config.Bind(
                "Fun",
                "Wobble Y Speed",
                1.4f,
                "Speed of the Y axis wobble loop."
            );
            WobbleYIntensity = Config.Bind(
                "Fun",
                "Wobble Y Intensity",
                0.2f,
                "Intensity of the Y axis wobble movement."
            );
            WobbleZSpeed = Config.Bind(
                "Fun",
                "Wobble Z Speed",
                1.4f,
                "Speed of the Z axis wobble loop."
            );
            WobbleZIntensity = Config.Bind(
                "Fun",
                "Wobble Z Intensity",
                0.0f,
                "Intensity of the Z axis wobble movement."
            );

            NoGroundRotationMode = Config.Bind(
                "Fun",
                "No Ground Rotation Mode",
                false,
                "Disables the ground angle detection rotation when offsets are active for swifter flat-looking movement according to the root."
            );

            // On foot config
            EnableOnFootYOffset = Config.Bind(
                "On Foot",
                "Enable On Foot Y Offset",
                true,
                "Master toggle for the On Foot Y Offset functionality."
            );

            OnFootYOffset = Config.Bind(
                "On Foot",
                "On Foot Y Offset",
                0.0f,
                "Height offset to prevent floor clipping for On Foot (e.g., custom flying animations)."
            );

            OnFootYOffsetGrindBypass = Config.Bind(
                "On Foot",
                "Y Offset Grind Bypass",
                true,
                "When grinding, reset the Y offset to default (0) for better visual alignment on rails."
            );

            // Skateboard config
            EnableSkateboardYOffset = Config.Bind(
                "Skateboard",
                "Enable Skateboard Y Offset",
                true,
                "Master toggle for the Skateboard Y Offset functionality."
            );

            SkateboardYOffset = Config.Bind(
                "Skateboard",
                "Skateboard Y Offset",
                0.0f,
                "Height offset to prevent floor clipping for the Skateboard."
            );

            YOffsetGrindBypass = Config.Bind(
                "Skateboard",
                "Y Offset Grind Bypass",
                true,
                "When grinding, reset the Y offset to default (0) for better visual alignment on rails."
            );

            // BMX config
            EnableBmxYOffset = Config.Bind(
                "BMX",
                "Enable BMX Y Offset",
                true,
                "Master toggle for the BMX Y Offset functionality."
            );

            BmxYOffset = Config.Bind(
                "BMX",
                "BMX Y Offset",
                0.0f,
                "Height offset to prevent floor clipping for the BMX."
            );

            BmxYOffsetGrindBypass = Config.Bind(
                "BMX",
                "Y Offset Grind Bypass",
                true,
                "When grinding, reset the Y offset to default (0) for better visual alignment on rails."
            );

            var harmony = new Harmony("com.desdezerotapes.nobrakezandmore");
            harmony.PatchAll();

            Logger.LogInfo("NoBrakezAndMore loaded with On Foot, Inline, BMX, Skateboard, Turn Strength, Drift Multipliers, Air Turns, Air Slides, and Hoverboard Wobble Support!");
        }

        private static bool IsRidingMoveStyle(string styleStr)
        {
            return styleStr == "SKATEBOARD"
                || styleStr == "4"
                || styleStr == "SPECIAL_SKATEBOARD"
                || styleStr == "INLINE"
                || styleStr == "SKATES"
                || styleStr == "BMX";
        }

        private static bool IsStyleWobbleAllowed(string styleStr)
        {
            if (!WobbleMode.Value)
                return false;

            bool isFoot = styleStr == "ON_FOOT";
            bool isSkateboard = styleStr == "SKATEBOARD" || styleStr == "4" || styleStr == "SPECIAL_SKATEBOARD";
            bool isInline = styleStr == "INLINE" || styleStr == "SKATES";
            bool isBmx = styleStr == "BMX";
            bool isRiding = isSkateboard || isInline || isBmx;

            switch (WobbleOnlyOn.Value)
            {
                case WobbleTargetMode.Movestyles:
                    if (!isRiding) return false;
                    if (isSkateboard) return EnableSkateboardWobble.Value;
                    if (isInline) return EnableInlineWobble.Value;
                    if (isBmx) return EnableBmxWobble.Value;
                    return false;

                case WobbleTargetMode.Foot:
                    return isFoot;

                case WobbleTargetMode.Both:
                    if (isFoot) return true;
                    if (isSkateboard) return EnableSkateboardWobble.Value;
                    if (isInline) return EnableInlineWobble.Value;
                    if (isBmx) return EnableBmxWobble.Value;
                    return true;

                default:
                    return false;
            }
        }

        // Run before Animator updates so Head/LookAt IK doesn't jitter on moving targets
        private void Update()
        {
            if (!MasterEnable.Value) return;

            Player player = WorldHandler.instance?.GetCurrentPlayer();
            if (player == null) return;

            MonoBehaviour charVis = Traverse.Create(player).Property("characterVisual").GetValue() as MonoBehaviour
                                    ?? Traverse.Create(player).Field("characterVisual").GetValue() as MonoBehaviour;

            if (charVis != null)
            {
                object moveStyleObj = Traverse.Create(player).Property("moveStyle").GetValue()
                                      ?? Traverse.Create(player).Field("moveStyle").GetValue();

                string styleStr = moveStyleObj != null ? moveStyleObj.ToString() : "ON_FOOT";

                var traverseCharVis = Traverse.Create(charVis);
                var feetIKField = traverseCharVis.Field("feetIK");

                if (!feetIKField.FieldExists())
                {
                    feetIKField = traverseCharVis.Property("feetIK");
                }

                bool isGrinding = player.IsGrinding();

                float targetOffset = 0f;
                bool shouldApplyOffset = false;

                if (styleStr == "ON_FOOT" && EnableOnFootYOffset.Value)
                {
                    if (!(OnFootYOffsetGrindBypass.Value && isGrinding))
                    {
                        targetOffset = OnFootYOffset.Value;
                        if (targetOffset != 0f) shouldApplyOffset = true;
                    }
                }
                else if ((styleStr == "SKATEBOARD" || styleStr == "4" || styleStr == "SPECIAL_SKATEBOARD") && EnableSkateboardYOffset.Value)
                {
                    if (!(YOffsetGrindBypass.Value && isGrinding))
                    {
                        targetOffset = SkateboardYOffset.Value;
                        if (targetOffset != 0f) shouldApplyOffset = true;
                    }
                }
                else if (styleStr == "BMX" && EnableBmxYOffset.Value)
                {
                    if (!(BmxYOffsetGrindBypass.Value && isGrinding))
                    {
                        targetOffset = BmxYOffset.Value;
                        if (targetOffset != 0f) shouldApplyOffset = true;
                    }
                }

                bool wobbleAllowedHere = IsStyleWobbleAllowed(styleStr);

                bool shouldApplyWobble = wobbleAllowedHere;
                if (shouldApplyWobble && IsRidingMoveStyle(styleStr))
                {
                    if ((styleStr == "SKATEBOARD" || styleStr == "4" || styleStr == "SPECIAL_SKATEBOARD") && YOffsetGrindBypass.Value && isGrinding)
                        shouldApplyWobble = false;
                    else if (styleStr == "BMX" && BmxYOffsetGrindBypass.Value && isGrinding)
                        shouldApplyWobble = false;
                }

                bool shouldModifyVisual = shouldApplyOffset || shouldApplyWobble;
                Vector3 targetLocalPos = Vector3.zero;

                if (shouldModifyVisual)
                {
                    if (!_wasOffsetApplied)
                    {
                        _originalFeetIK = feetIKField.GetValue<bool>();
                        _wasOffsetApplied = true;
                    }

                    if (shouldApplyWobble)
                    {
                        float t = Time.time;
                        float wobbleX = Mathf.Sin(t * WobbleXSpeed.Value) * WobbleXIntensity.Value;
                        float wobbleY = Mathf.Sin(t * WobbleYSpeed.Value) * WobbleYIntensity.Value;
                        float wobbleZ = Mathf.Cos(t * WobbleZSpeed.Value) * WobbleZIntensity.Value;

                        targetLocalPos = new Vector3(wobbleX, targetOffset + wobbleY, wobbleZ);
                    }
                    else
                    {
                        targetLocalPos = new Vector3(0f, targetOffset, 0f);
                    }

                    // Turn off feet IK while offset is active so the engine doesn't snap feet back to the floor
                    feetIKField.SetValue(false);
                }
                else
                {
                    if (_wasOffsetApplied)
                    {
                        targetLocalPos = Vector3.zero;

                        feetIKField.SetValue(_originalFeetIK);

                        _wasOffsetApplied = false;
                    }
                }

                charVis.transform.localPosition = targetLocalPos;
            }
        }

        // Override ground-normal rotation in LateUpdate after native rotation runs
        private void LateUpdate()
        {
            if (!MasterEnable.Value || !NoGroundRotationMode.Value) return;

            if (!_wasOffsetApplied) return;

            Player player = WorldHandler.instance?.GetCurrentPlayer();
            if (player == null) return;

            Transform visualTf = Traverse.Create(player).Field("visualTf").GetValue<Transform>();
            if (visualTf != null)
            {
                // Keep yaw facing direction while locking up axis to world up
                Vector3 flatForward = visualTf.forward;
                flatForward.y = 0f;

                if (flatForward.sqrMagnitude > 0.001f)
                {
                    visualTf.rotation = Quaternion.LookRotation(flatForward.normalized, Vector3.up);
                }
            }
        }
    }

    namespace Patches
    {
        [HarmonyPatch(typeof(Player))]
        public class PlayerPatch
        {
            [HarmonyPatch(nameof(Player.PlayAnim), new[] { typeof(int), typeof(bool), typeof(bool), typeof(float) })]
            [HarmonyPrefix]
            public static void PlayAnim_Prefix(Player __instance, ref int newAnim)
            {
                if (!Plugin.MasterEnable.Value || !Plugin.NoBrakeAfterBoosting.Value)
                {
                    return;
                }

                int boostBrakeHash = Animator.StringToHash("boostBrake");
                if (newAnim == boostBrakeHash)
                {
                    // Let QuickTurn keep its own animation
                    object currentAbility = Traverse.Create(__instance).Property("ability").GetValue()
                                            ?? Traverse.Create(__instance).Field("ability").GetValue();

                    if (currentAbility != null)
                    {
                        if (currentAbility.GetType().Name.Contains("QuickTurn"))
                        {
                            return;
                        }
                    }

                    // Pick base animation from movement input so the character doesn't freeze in a pose
                    Vector3 moveInput = Traverse.Create(__instance).Field("moveInput").GetValue<Vector3>();
                    bool isMoving = moveInput.sqrMagnitude > 0.01f;

                    object moveStyleObj = Traverse.Create(__instance).Property("moveStyle").GetValue()
                                           ?? Traverse.Create(__instance).Field("moveStyle").GetValue();

                    string styleStr = moveStyleObj != null ? moveStyleObj.ToString() : "ON_FOOT";

                    string baseAnim = isMoving ? "run" : "idle";

                    if (styleStr == "ON_FOOT" && !isMoving)
                    {
                        baseAnim = "stopRun";
                    }

                    // Base state hash is enough since animator layers handle style-specific animations
                    newAnim = Animator.StringToHash(baseAnim);
                }
            }
        }

        [HarmonyPatch(typeof(MovementMotor), nameof(MovementMotor.Rotate))]
        public class MovementMotorRotatePatch
        {
            public static void Prefix(MovementMotor __instance, ref float rotSpeed)
            {
                if (!Plugin.MasterEnable.Value || !Plugin.EnableTurnStrength.Value)
                {
                    return;
                }

                Player player = WorldHandler.instance?.GetCurrentPlayer();
                if (player == null || player.motor != __instance)
                {
                    return;
                }

                object moveStyleObj = Traverse.Create(player).Property("moveStyle").GetValue()
                                       ?? Traverse.Create(player).Field("moveStyle").GetValue();

                string styleStr = moveStyleObj != null ? moveStyleObj.ToString() : "ON_FOOT";

                bool isGrounded = player.motor != null && player.motor.isGrounded;

                float multiplier = 1f;
                float driftMultiplier = 1f;
                bool vanillaAirTurn = false;
                bool airSlideToggle = false;
                float airSlideStrength = 1f;

                if (styleStr == "ON_FOOT")
                {
                    multiplier = Plugin.OnFootTurnStrength.Value;
                    driftMultiplier = Plugin.OnFootDriftMultiplier.Value;
                    vanillaAirTurn = Plugin.OnFootVanillaAirTurn.Value;
                    airSlideToggle = Plugin.OnFootAirSlideToggle.Value;
                    airSlideStrength = Plugin.OnFootAirSlideStrength.Value;
                }
                else if (styleStr == "INLINE" || styleStr == "SKATES")
                {
                    multiplier = Plugin.InlineTurnStrength.Value;
                    driftMultiplier = Plugin.InlineDriftMultiplier.Value;
                    vanillaAirTurn = Plugin.InlineVanillaAirTurn.Value;
                    airSlideToggle = Plugin.InlineAirSlideToggle.Value;
                    airSlideStrength = Plugin.InlineAirSlideStrength.Value;
                }
                else if (styleStr == "SKATEBOARD" || styleStr == "4" || styleStr == "SPECIAL_SKATEBOARD")
                {
                    multiplier = Plugin.SkateboardTurnStrength.Value;
                    driftMultiplier = Plugin.SkateboardDriftMultiplier.Value;
                    vanillaAirTurn = Plugin.SkateboardVanillaAirTurn.Value;
                    airSlideToggle = Plugin.SkateboardAirSlideToggle.Value;
                    airSlideStrength = Plugin.SkateboardAirSlideStrength.Value;
                }
                else if (styleStr == "BMX")
                {
                    multiplier = Plugin.BmxTurnStrength.Value;
                    driftMultiplier = Plugin.BmxDriftMultiplier.Value;
                    vanillaAirTurn = Plugin.BmxVanillaAirTurn.Value;
                    airSlideToggle = Plugin.BmxAirSlideToggle.Value;
                    airSlideStrength = Plugin.BmxAirSlideStrength.Value;
                }

                // Check active ability or slideAbility reference for grounded slides
                bool isSliding = false;
                object currentAbility = Traverse.Create(player).Property("ability").GetValue()
                                        ?? Traverse.Create(player).Field("ability").GetValue();
                if (currentAbility != null)
                {
                    if (currentAbility.GetType().Name.Contains("Slide"))
                    {
                        isSliding = true;
                    }
                    else
                    {
                        object slideAbilityObj = Traverse.Create(player).Property("slideAbility").GetValue()
                                                 ?? Traverse.Create(player).Field("slideAbility").GetValue();
                        if (slideAbilityObj != null && currentAbility == slideAbilityObj)
                        {
                            isSliding = true;
                        }
                    }
                }

                // Check direct and buffered slideButtonHeld state for mid-air slides
                bool slideButtonHeld = false;
                object slideHeldObj = Traverse.Create(player).Field("slideButtonHeld").GetValue()
                                      ?? Traverse.Create(player).Property("slideButtonHeld").GetValue();
                if (slideHeldObj is bool bVal)
                {
                    slideButtonHeld = bVal;
                }
                else
                {
                    object inputBufferObj = Traverse.Create(player).Field("inputBuffer").GetValue()
                                            ?? Traverse.Create(player).Property("inputBuffer").GetValue();
                    if (inputBufferObj != null)
                    {
                        object bufSlide = Traverse.Create(inputBufferObj).Field("slideButtonHeld").GetValue()
                                          ?? Traverse.Create(inputBufferObj).Property("slideButtonHeld").GetValue();
                        if (bufSlide is bool bBuf)
                        {
                            slideButtonHeld = bBuf;
                        }
                    }
                }

                float finalMultiplier = multiplier;

                if (!isGrounded)
                {
                    if (airSlideToggle && slideButtonHeld)
                    {
                        finalMultiplier = airSlideStrength;
                    }
                    else if (vanillaAirTurn)
                    {
                        finalMultiplier = 1f;
                    }
                }
                else
                {
                    if (isSliding)
                    {
                        finalMultiplier *= driftMultiplier;
                    }
                }

                rotSpeed *= finalMultiplier;
            }
        }
    }
}