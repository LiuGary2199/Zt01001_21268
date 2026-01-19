using Lofelt.NiceVibrations;
using UnityEngine;
using UnityEngine.UI;

public class NewSettingPanel : BaseUIForms
{
    public Button musicBtn;
    public Button soundBtn;
    public Button vibrationBtn;

    public Button closeBtn;

    public GameObject musicOn;
    public GameObject musicOff;
    public GameObject soundOn;
    public GameObject soundOff;
    public GameObject vibrationOn;
    public GameObject vibrationOff;

    private string vibrationKey;

    protected override void Awake()
    {
        base.Awake();
        vibrationKey = "sv_vibrationType";
        if (!PlayerPrefs.HasKey(vibrationKey))
        {
            SaveDataManager.SetInt(vibrationKey, 1);
        }
    }

    public override void Display()
    {
        base.Display();
        musicOn.gameObject.SetActive(MusicMgr.GetInstance().BgMusicSwitch);
        musicOff.gameObject.SetActive(!MusicMgr.GetInstance().BgMusicSwitch);

        soundOn.gameObject.SetActive(MusicMgr.GetInstance().EffectMusicSwitch);
        soundOff.gameObject.SetActive(!MusicMgr.GetInstance().EffectMusicSwitch);

        vibrationOn.gameObject.SetActive(SaveDataManager.GetInt(vibrationKey) == 1);
        vibrationOff.gameObject.SetActive(SaveDataManager.GetInt(vibrationKey) != 1);
    }

    // Start is called before the first frame update
    void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            CloseUIForm(GetType().Name);
            PlinkoManager.Instance.ReStartGame();
        });

        musicBtn.onClick.AddListener(() =>
        {
            MusicMgr.GetInstance().BgMusicSwitch = !MusicMgr.GetInstance().BgMusicSwitch;
            musicOn.gameObject.SetActive(MusicMgr.GetInstance().BgMusicSwitch);
            musicOff.gameObject.SetActive(!MusicMgr.GetInstance().BgMusicSwitch);
        });
        soundBtn.onClick.AddListener(() =>
        {
            MusicMgr.GetInstance().EffectMusicSwitch = !MusicMgr.GetInstance().EffectMusicSwitch;
            soundOn.gameObject.SetActive(MusicMgr.GetInstance().EffectMusicSwitch);
            soundOff.gameObject.SetActive(!MusicMgr.GetInstance().EffectMusicSwitch);
        });

        vibrationBtn.onClick.AddListener(() =>
        {
            int vibrationType = SaveDataManager.GetInt(vibrationKey) * -1;
            vibrationOn.gameObject.SetActive((vibrationType == 1));
            vibrationOff.gameObject.SetActive((vibrationType != 1));
            SaveDataManager.SetInt(vibrationKey, vibrationType);
            HapticController.hapticsEnabled = (vibrationType == 1);
        });
    }
}