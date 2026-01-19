using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Random = UnityEngine.Random;

public class FlyScript : MonoBehaviour
{
    public GameObject boxImg;
    public Button boxBtn;
    public GameObject bubbleGifImage;
    private Sequence _seq1;
    private Sequence _seq2;


    void Start()
    {
        FlyMoveAction();

        boxBtn.onClick.AddListener(() =>
        {
            PopAction();
            FlyBoxController.Instance.ShowBonusPanel();
        });
    }


    public void FlyPause()
    {
        SetBtnDisable();
        transform.DOPause();
        _seq1.Pause();
        _seq2.Pause();
    }

    public void FlyResume()
    {
        SetBtnEnable();
        transform.DOPlay();
        _seq1.Play();
        _seq2.Play();
    }

    public void SetBtnEnable()
    {
        boxBtn.enabled = true;
    }

    public void SetBtnDisable()
    {
        boxBtn.enabled = false;
    }

    private void PopAction()
    {
        boxImg.SetActive(false);
        boxBtn.gameObject.SetActive(false);
        bubbleGifImage.SetActive(true);
    }


    private void FlyMoveAction()
    {
        _seq1 = DOTween.Sequence();
        _seq2 = DOTween.Sequence();
        int leftOrRight = Random.Range(0, 2);
        if (leftOrRight == 0)
        {
            transform.localPosition = new Vector3(-450f, 0, 0);
            _seq1.Append(transform.DOLocalMoveY(150f + Random.Range(-50f, 50f), 2.5f).SetEase(Ease.InSine));
            _seq1.Append(transform.DOLocalMoveY(0, 2.5f).SetEase(Ease.InSine));
            _seq1.SetLoops(-1);
            _seq1.Play();

            _seq2.Append(transform.DOScale(1.1f, 0.5f).SetEase(Ease.Linear));
            _seq2.Append(transform.DOScale(1f, 0.5f).SetEase(Ease.Linear));
            _seq2.SetLoops(-1);
            _seq2.Play();
            transform.DOLocalMoveX(450, 10f).SetEase(Ease.Linear).OnComplete(() =>
            {
                _seq1.Kill();
                _seq2.Kill();
                transform.DOKill();
                GetComponent<RectTransform>().DOKill();
                Destroy(gameObject);
            });
        }
        else
        {
            transform.localPosition = new Vector3(450, 0, 0);
            _seq1.Append(transform.DOLocalMoveY(150f + Random.Range(-50f, 50f), 2.5f).SetEase(Ease.InSine));
            _seq1.Append(transform.DOLocalMoveY(0, 2.5f).SetEase(Ease.InSine));
            _seq1.SetLoops(-1);
            _seq1.Play();

            _seq2.Append(transform.DOScale(1.1f, 0.5f).SetEase(Ease.Linear));
            _seq2.Append(transform.DOScale(1f, 0.5f).SetEase(Ease.Linear));
            _seq2.SetLoops(-1);
            _seq2.Play();
            transform.DOLocalMoveX(-450, 10f).SetEase(Ease.Linear).OnComplete(() =>
            {
                _seq1.Kill();
                _seq2.Kill();
                transform.DOKill();
                GetComponent<RectTransform>().DOKill();
                Destroy(gameObject);
            });
        }
    }
}