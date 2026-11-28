using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace UnitySpriteAnimation {
    /// <summary>
    /// SpriteAnimator を Timeline から駆動する Track
    /// </summary>
    [TrackBindingType(typeof(SpriteAnimator))]
    [TrackClipType(typeof(SpriteAnimationPlayableAsset))]
    [TrackColor(0.4f, 0.8f, 0.6f)]
    public sealed class SpriteAnimationTrack : TrackAsset {
        /// <inheritdoc />
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) {
            return ScriptPlayable<SpriteAnimationTrackMixerBehaviour>.Create(graph, inputCount);
        }

        /// <inheritdoc />
        public override void GatherProperties(PlayableDirector director, IPropertyCollector driver) {
            base.GatherProperties(director, driver);
            if (director.GetGenericBinding(this) is not ImageSpriteAnimator animator) {
                return;
            }

            GatherImageProperties(driver, animator.TargetImage);
            var bindings = animator.ExtensionLayerBindings;
            if (bindings == null) {
                return;
            }

            foreach (var binding in bindings) {
                if (binding?.Target is Image image && image != null && image.gameObject != animator.gameObject) {
                    GatherImageProperties(driver, image);
                }
            }
        }

        /// <summary>
        /// プレビューで変更する Image のプロパティを登録する
        /// </summary>
        private void GatherImageProperties(IPropertyCollector driver, Image image) {
            if (image == null) {
                return;
            }

            driver.AddFromName(image, "m_Sprite");
            driver.AddFromName(image, "m_Enabled");
            driver.AddFromName(image, "m_Material");
        }
    }
}
