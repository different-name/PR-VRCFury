using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using VF.Builder;
using VF.Feature.Base;
using VF.Injector;
using VF.Inspector;
using VF.Model.Feature;
using VF.Service;
using VF.Utils;
using VF.Utils.Controller;

namespace VF.Feature {
    [FeatureTitle("Hide In Menu Preview")]
    [FeatureRootOnly]
    [FeatureOnlyOneAllowed]
    internal class HideInMenuPreviewBuilder : FeatureBuilder<HideInMenuPreview> {
        [VFAutowired] private readonly VFGameObject avatarObject;
        [VFAutowired] private readonly FixWriteDefaultsService fixWriteDefaults;
        [VFAutowired] private readonly ClipFactoryService clipFactory;

        // The menu preview runs no animator: hide the avatar there by disabling its renderers in the raw uploaded
        // state, and record enabled=1 in the FX defaults (after RecordAllDefaults) so worn/animations-disabled restore.
        [FeatureBuilderAction(FeatureOrder.ActionConflictResolver)]
        public void Apply() {
            var renderers = avatarObject.GetComponentsInSelfAndChildren<Renderer>()
                .Where(r => r != null && r.enabled)
                .ToList();

            var probe = clipFactory.NewClip("HideInMenuPreview (defaults probe)", usePrefix: false);
            foreach (var r in renderers) probe.SetEnabled(r, true);
            foreach (var (binding, _) in probe.GetAllCurves()) {
                fixWriteDefaults.RecordDefaultNow(binding, isFloat: true, force: true);
            }

            foreach (var r in renderers) r.enabled = false;

            Debug.Log($"[HideInMenuPreview] hid {renderers.Count} renderer(s) in the raw uploaded state");
        }

        [FeatureEditor]
        public static VisualElement Editor() {
            return VRCFuryEditorUtils.Info(
                "This feature hides the avatar in VRChat's avatar menu preview, while leaving it fully visible when worn.");
        }
    }
}
