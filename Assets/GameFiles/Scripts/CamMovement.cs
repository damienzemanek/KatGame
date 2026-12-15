using System;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class CamMovement : MonoBehaviour
{
    [Required] public CharacterController cont;
    [FormerlySerializedAs("camTarg")] [Required] public Transform camZoomTarg;
    
    [BoxGroup("Zoom")] [FormerlySerializedAs("localZMinMax")] public Vector2 zoomLocalZMinMax;
    [BoxGroup("Zoom")] public float smoothing;
    [BoxGroup("Zoom")] [ReadOnly] public Vector3 smoothingVel;
    [BoxGroup("Zoom")] Vector3 orig;
    [BoxGroup("Zoom")] [ShowInInspector, ReadOnly] Vector3 maxBack;
    [BoxGroup("Zoom")] [ShowInInspector, ReadOnly] Vector3 maxFwd;

    [BoxGroup("Move")] Vector3 origPos;
    [BoxGroup("Move")] public float moveSpeedScalar = 5f;
    [BoxGroup("Move")] public Vector2 zoomMoveRemap = new Vector2(0.5f, 3f);
    
    #if UNITY_EDITOR
    private void OnValidate()
    {
        maxBack = new Vector3(orig.x, orig.y, zoomLocalZMinMax.x);
        maxFwd = new Vector3(orig.x,  orig.y, zoomLocalZMinMax.y);
    }
    #endif
    
    private void Awake()
    {
        orig = camZoomTarg.localPosition;
        maxBack = new Vector3(orig.x, orig.y, zoomLocalZMinMax.x);
        maxFwd = new Vector3(orig.x,  orig.y, zoomLocalZMinMax.y);
    }

    public void Move(Vector2 input)
    {
        Vector3 fwd = camZoomTarg.forward.With(y: 0).normalized;
        Vector3 rgt = camZoomTarg.right.With(y: 0).normalized;

        Vector3 moveDirection = fwd * input.y + rgt * input.x;

        float zoomMultiplier = Mathf.Lerp(
            zoomMoveRemap.y,
            zoomMoveRemap.x,
            zoomDiff / 50f
        );
        cont.Move(moveDirection.normalized * ((moveSpeedScalar * zoomMultiplier) * Time.deltaTime));
       
        orig = camZoomTarg.localPosition;
        maxBack = new Vector3(orig.x, orig.y, zoomLocalZMinMax.x);
        maxFwd = new Vector3(orig.x,  orig.y, zoomLocalZMinMax.y);
    }

    public float zoomDiff
    {
        get
        {
            var ret = maxBack.z - camZoomTarg.transform.localPosition.z;
            ret = Mathf.Abs(ret);
            return ret;
        }
    }

    public void ZoomBack()
    {
        camZoomTarg.transform.localPosition = Vector3.SmoothDamp(
            camZoomTarg.transform.localPosition,
            maxBack,
            ref smoothingVel,
            smoothing);
        //Debug.Log(zoomDiff);
    }

    public void ZoomFwd()
    {
        camZoomTarg.transform.localPosition = Vector3.SmoothDamp(
            camZoomTarg.transform.localPosition,
            maxFwd,
            ref smoothingVel,
            smoothing);
        //Debug.Log(zoomDiff);
    }
}