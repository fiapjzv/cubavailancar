using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public partial class VFX
{
    [SerializeField]
    private GameObject[] _cardboardExplosionObjs = null!;

    [SerializeField]
    private Material[] _explosionMaterials = null!;

    private MeshRenderer[] _cardboardExplosionMeshes = null!;
    private WaitForSeconds _cardboardExplosionFrameWait = null!;
    private Coroutine? _cardboardExplosionAnimationCoroutine;

    private Vector3 _cardboardExplosionBaseScale;

    private void SetupCardboardExplosion()
    {
        _cardboardExplosionFrameWait = new WaitForSeconds(CARDBOARD_EXPLOSION_FRAME_TIME);
        _cardboardExplosionMeshes = new MeshRenderer[_cardboardExplosionObjs.Length];

        for (var i = 0; i < _cardboardExplosionObjs.Length; i++)
        {
            var obj = _cardboardExplosionObjs[i];
            _cardboardExplosionMeshes[i] = obj.GetComponent<MeshRenderer>();

            // NOTE: this is not a mistake we should be using the base same value for any of the meshes
            _cardboardExplosionBaseScale = obj.transform.localScale;
            obj.SetActive(false);
        }
    }

    private void CardboardExplosion(RocketCollidedWithAsteroidEvt evt)
    {
        if (_cardboardExplosionAnimationCoroutine is not null)
        {
            StopCoroutine(_cardboardExplosionAnimationCoroutine);
            Logger.Error?.Log(
                "Detected CardboardExplosion during another explosion! "
                    + "This should sync with the invulnerability time so that cannot happen."
            );
        }

        for (var i = 0; i < _cardboardExplosionObjs.Length; i++)
        {
            var obj = _cardboardExplosionObjs[i];

            var depthOffset = Vector3.forward * (1 + (2 * i));
            obj.transform.position = evt.ContactPoint + depthOffset;

            obj.SetActive(true);
        }

        _cardboardExplosionAnimationCoroutine = StartCoroutine(ExecuteStopMotionAnimation());
    }

    private IEnumerator ExecuteStopMotionAnimation()
    {
        Logger.Debug?.Log("Starting cardboard explosion animation!");

        var timeElapsed = 0f;
        var currentFrame = 0;

        while (timeElapsed < CARDBOARD_EXPLOSION_DURATION)
        {
            for (var i = 0; i < _cardboardExplosionObjs.Length; i++)
            {
                var currObj = _cardboardExplosionObjs[i];
                var currMesh = _cardboardExplosionMeshes[i];

                if (_explosionMaterials is { Length: > 0 })
                {
                    // Offset the starting frame based on depth index to ensure layers don't display the exact same frame
                    var materialIndex = (currentFrame + i) % _explosionMaterials.Length;
                    currMesh.sharedMaterial = _explosionMaterials[materialIndex];
                }

                var randomScaleFactor = Random.Range(CARDBOARD_EXPLOSION_MIN_SCALE, CARDBOARD_EXPLOSION_MAX_SCALE);
                var depthScaleFactor = 1f + i * CARDBOARD_EXPLOSION_DEPTH_SCALE_FACTOR;
                currObj.transform.localScale = _cardboardExplosionBaseScale * (randomScaleFactor * depthScaleFactor);

                var randomZRotation = Random.Range(0f, 360f);
                currObj.transform.Rotate(0f, 0f, randomZRotation, Space.World);
            }

            currentFrame++;
            timeElapsed += CARDBOARD_EXPLOSION_FRAME_TIME;

            yield return _cardboardExplosionFrameWait;
        }

        for (var i = 0; i < _cardboardExplosionObjs.Length; i++)
        {
            _cardboardExplosionObjs[i].SetActive(false);
        }

        _cardboardExplosionAnimationCoroutine = null;
    }

    private const float CARDBOARD_EXPLOSION_FRAME_TIME = 0.08f;
    private const float CARDBOARD_EXPLOSION_DURATION = 0.4f;
    private const float CARDBOARD_EXPLOSION_MIN_SCALE = 0.6f;
    private const float CARDBOARD_EXPLOSION_MAX_SCALE = 1.1f;
    private const float CARDBOARD_EXPLOSION_DEPTH_SCALE_FACTOR = 0.9f;
}
