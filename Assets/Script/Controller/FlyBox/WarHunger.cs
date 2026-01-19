using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Random = UnityEngine.Random;

public class WarHunger : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("boxImg")]    public GameObject RidDew;
[UnityEngine.Serialization.FormerlySerializedAs("boxBtn")]    public Button RidPen;
[UnityEngine.Serialization.FormerlySerializedAs("bubbleGifImage")]    public GameObject OffendInkLocal;
    private Sequence _Ala1;
    private Sequence _Ala2;


    void Start()
    {
        WarRuinTimely();

        RidPen.onClick.AddListener(() =>
        {
            TowTimely();
            WarOldTyrannical.Instance.LaneGoodsIndus();
        });
    }


    public void WarGlide()
    {
        YewPenDisdain();
        transform.DOPause();
        _Ala1.Pause();
        _Ala2.Pause();
    }

    public void WarExempt()
    {
        YewPenFungal();
        transform.DOPlay();
        _Ala1.Play();
        _Ala2.Play();
    }

    public void YewPenFungal()
    {
        RidPen.enabled = true;
    }

    public void YewPenDisdain()
    {
        RidPen.enabled = false;
    }

    private void TowTimely()
    {
        RidDew.SetActive(false);
        RidPen.gameObject.SetActive(false);
        OffendInkLocal.SetActive(true);
    }


    private void WarRuinTimely()
    {
        _Ala1 = DOTween.Sequence();
        _Ala2 = DOTween.Sequence();
        int leftOrRight = Random.Range(0, 2);
        if (leftOrRight == 0)
        {
            transform.localPosition = new Vector3(-450f, 0, 0);
            _Ala1.Append(transform.DOLocalMoveY(150f + Random.Range(-50f, 50f), 2.5f).SetEase(Ease.InSine));
            _Ala1.Append(transform.DOLocalMoveY(0, 2.5f).SetEase(Ease.InSine));
            _Ala1.SetLoops(-1);
            _Ala1.Play();

            _Ala2.Append(transform.DOScale(1.1f, 0.5f).SetEase(Ease.Linear));
            _Ala2.Append(transform.DOScale(1f, 0.5f).SetEase(Ease.Linear));
            _Ala2.SetLoops(-1);
            _Ala2.Play();
            transform.DOLocalMoveX(450, 10f).SetEase(Ease.Linear).OnComplete(() =>
            {
                _Ala1.Kill();
                _Ala2.Kill();
                transform.DOKill();
                GetComponent<RectTransform>().DOKill();
                Destroy(gameObject);
            });
        }
        else
        {
            transform.localPosition = new Vector3(450, 0, 0);
            _Ala1.Append(transform.DOLocalMoveY(150f + Random.Range(-50f, 50f), 2.5f).SetEase(Ease.InSine));
            _Ala1.Append(transform.DOLocalMoveY(0, 2.5f).SetEase(Ease.InSine));
            _Ala1.SetLoops(-1);
            _Ala1.Play();

            _Ala2.Append(transform.DOScale(1.1f, 0.5f).SetEase(Ease.Linear));
            _Ala2.Append(transform.DOScale(1f, 0.5f).SetEase(Ease.Linear));
            _Ala2.SetLoops(-1);
            _Ala2.Play();
            transform.DOLocalMoveX(-450, 10f).SetEase(Ease.Linear).OnComplete(() =>
            {
                _Ala1.Kill();
                _Ala2.Kill();
                transform.DOKill();
                GetComponent<RectTransform>().DOKill();
                Destroy(gameObject);
            });
        }
    }
}