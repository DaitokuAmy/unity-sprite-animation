using UnityEngine;
using UnityEngine.UI;

namespace UnitySpriteAnimation {
    /// <summary>
    /// Image に SpriteAnimation を適用するプレイヤー
    /// </summary>
    public sealed class ImageSpriteAnimator : SpriteAnimator {
        [SerializeField, Tooltip("通常表示に使用する Image")]
        private Image _image;

        private Material _sourceMaterial;
        private Material _runtimeMaterial;
        private Image _unanimatedImage;
        private Sprite _unanimatedSprite;
        private bool _unanimatedImageEnabled;

        /// <inheritdoc />
        protected override bool CanUseFlipBookBlend => SupportsFlipBookBlendMaterial(GetSourceMaterial());

        /// <inheritdoc />
        protected override bool PreserveDisplayWithoutStartupClip => true;

        internal Image TargetImage => _image != null ? _image : GetComponent<Image>();

        /// <inheritdoc />
        protected override void ApplySingleSprite(Sprite sprite) {
            EnsureComponents();
            if (_image == null) {
                return;
            }

            ApplyImageSprite(sprite);

            var material = GetRuntimeMaterial();
            if (SupportsFlipBookBlendMaterial(material)) {
                ResetFlipBookBlendMaterialProperties(material, sprite);
                _image.SetMaterialDirty();
            }
        }

        /// <inheritdoc />
        protected override void ApplyFlipBookBlend(Sprite fromSprite, Sprite toSprite, float fadeProgress) {
            EnsureComponents();
            if (_image == null) {
                return;
            }

            var material = GetRuntimeMaterial();
            if (!SupportsFlipBookBlendMaterial(material)) {
                ApplySingleSprite(toSprite);
                return;
            }

            ApplyImageSprite(toSprite);
            ApplyFlipBookBlendMaterialProperties(material, toSprite, fromSprite, fadeProgress);
            _image.SetMaterialDirty();
        }

        /// <inheritdoc />
        protected override void CaptureUnanimatedDisplay() {
            EnsureComponents();
            _unanimatedImage = _image;
            if (_unanimatedImage != null) {
                _unanimatedSprite = _unanimatedImage.sprite;
                _unanimatedImageEnabled = _unanimatedImage.enabled;
            }
        }

        /// <inheritdoc />
        protected override void RestoreUnanimatedDisplay() {
            if (_unanimatedImage != null) {
                _unanimatedImage.sprite = _unanimatedSprite;
                _unanimatedImage.enabled = _unanimatedImageEnabled;
                ReleaseRuntimeMaterial();
            }

            _unanimatedImage = null;
            _unanimatedSprite = null;
        }

        /// <summary>
        /// 破棄時に生成済み Material を解放する
        /// </summary>
        private void OnDestroy() {
            ReleaseExtensionLayerMaterials();
            if (_image != null && _runtimeMaterial != null && _image.material == _runtimeMaterial) {
                _image.material = _sourceMaterial;
                _image.SetMaterialDirty();
            }

            if (_runtimeMaterial == null) {
                return;
            }

            if (Application.isPlaying) {
                Destroy(_runtimeMaterial);
                return;
            }

            DestroyImmediate(_runtimeMaterial);
        }

        /// <summary>
        /// Component の初期参照を補完する
        /// </summary>
        private void Reset() {
            _image = GetComponent<Image>();
        }

        /// <summary>
        /// 必要な Component 参照を補完する
        /// </summary>
        private void EnsureComponents() {
            if (_image == null) {
                _image = GetComponent<Image>();
            }
        }

        /// <summary>
        /// 元となる Material を取得する
        /// </summary>
        /// <returns>現在明示的に設定されている Material</returns>
        private Material GetSourceMaterial() {
            EnsureComponents();
            if (_image == null) {
                return null;
            }

            if (_runtimeMaterial != null && _image.material == _runtimeMaterial) {
                return _sourceMaterial;
            }

            var material = _image.material;
            if (material == null || material == Graphic.defaultGraphicMaterial) {
                return null;
            }

            return material;
        }

        /// <summary>
        /// FlipBookBlend に使う複製済み Material を取得する
        /// </summary>
        /// <returns>Image 専用の Material</returns>
        private Material GetRuntimeMaterial() {
            EnsureComponents();
            if (_image == null) {
                return null;
            }

            var sourceMaterial = GetSourceMaterial();
            if (!SupportsFlipBookBlendMaterial(sourceMaterial)) {
                return null;
            }

            if (_runtimeMaterial != null && _sourceMaterial == sourceMaterial) {
                return _runtimeMaterial;
            }

            ReleaseRuntimeMaterial();

            _sourceMaterial = sourceMaterial;
            _runtimeMaterial = new Material(sourceMaterial) {
                hideFlags = HideFlags.HideAndDontSave,
                name = $"{sourceMaterial.name} (Clone)"
            };

            _image.material = _runtimeMaterial;
            _image.SetMaterialDirty();
            return _runtimeMaterial;
        }

        /// <summary>
        /// 複製済み Material を解放する
        /// </summary>
        private void ReleaseRuntimeMaterial() {
            if (_runtimeMaterial == null) {
                return;
            }

            if (_image != null && _image.material == _runtimeMaterial) {
                _image.material = _sourceMaterial;
                _image.SetMaterialDirty();
            }

            if (Application.isPlaying) {
                Destroy(_runtimeMaterial);
            }
            else {
                DestroyImmediate(_runtimeMaterial);
            }

            _runtimeMaterial = null;
            _sourceMaterial = null;
        }

        /// <summary>
        /// Image の表示状態を設定する
        /// </summary>
        /// <param name="sprite">表示する Sprite</param>
        private void ApplyImageSprite(Sprite sprite) {
            _image.sprite = sprite;
            _image.enabled = sprite != null && _image.color.a > 0.0f;
        }
    }
}
