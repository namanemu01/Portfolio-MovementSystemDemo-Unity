using System;
using UnityEngine;
using UnityEngine.UI;

namespace MovementStstem
{
    /// <summary>
    /// Day 2: 体力条 UI
    /// </summary>
    public class StaminaBarUI : MonoBehaviour
    {
        //应用过来，这样可以直接点这个文件里面的内容
        [Header("References")]
        [SerializeField] private PlayerStamina playerStamina;

        //添加圆环
        [Header("Ring Sprite")]
        [SerializeField] private Sprite ringSprite;

        //圆环数值
        [Header("Visual Settings")]
        [SerializeField] private float ringSize = 100f;
        //[SerializeField] private float ringThickness = 15f;

        //圆环颜色
        [Header("Colors")]
        [SerializeField] private Color backgroundColor = Color.gray;
        [SerializeField] private Color highStaminaColor = Color.green;
        [SerializeField] private Color midStaminaColor = Color.yellow;
        [SerializeField] private Color lowStaminaColor = Color.red;

        //临界值
        [Header("Thresholds")]
        [SerializeField][Range(0f, 1f)] private float midThresholds = 0.6f;
        [SerializeField][Range(0f, 1f)] private float lowThresholds = 0.3f;

        // 组件引用，画布
        private Canvas staminaCanvas;
        private Image backgroundRing;
        private Image fillRing;
        private CanvasGroup staminaCanvasGroup;

        //关于想要没有变化就隐藏体力条的逻辑
        private float lastStaminaChangeTime;
        private float hideTime = 2f;

        private float lastStaminaValue;


        private void Start()
        {
            // 如果没有拖拽，自动在场景里找，先处理逻辑
            if (playerStamina == null)
            {
                playerStamina = FindObjectOfType<PlayerStamina>();
            }
            if (playerStamina == null)
            {
                Debug.LogError("[StaminaBarUI] 找不到 PlayerStamina！", this);
                enabled = false;
                return;
            }

            // 如果 ringSprite 没有赋值，报错
            if (ringSprite == null)
            {
                Debug.LogError("[StaminaBarUI] 没有赋值 Ring Sprite！", this);
                enabled = false;
                return;
            }
            // 记录初始体力值
            lastStaminaValue = playerStamina.CurrentStamina;

            //如果都ok就创建
            CreateStaminaUI();
        }

        private void Update()
        {
            //帧更新体力条
            if(playerStamina == null || staminaCanvas == null)
            {
                return;
            }
            //除法：当前值 ÷ 最大值，得到 0 ~1 之间的小数 ratio：占比
            float ratio = playerStamina.CurrentStamina / playerStamina.MaxStamina;

            //更新填充
            fillRing.fillAmount = ratio;
            //根据ratio更新颜色、
            fillRing.color = GetStaminaColor(ratio);

            //更新隐藏逻辑，只有当体力条发生变化时，才会更新 lastStaminaChangeTime
            float currentStamina = playerStamina.CurrentStamina;

            if (currentStamina < lastStaminaValue)
            {
                lastStaminaChangeTime = Time.time;
            }
            lastStaminaValue = currentStamina;


            //体力条，如果一秒内没有主动触发的变化，就隐藏体力条
            if (Time.time - lastStaminaChangeTime > hideTime)
            {
                staminaCanvasGroup.alpha = Mathf.Lerp(staminaCanvasGroup.alpha, 0, Time.deltaTime * 3);
                //staminaCanvas.gameObject.SetActive(false);//隐藏
            }
            else
            {
                staminaCanvasGroup.alpha = 1f;
                //staminaCanvas.gameObject.SetActive(true);
            }

            if (Camera.main != null)
            {
                //让画布始终对着相机方向
                staminaCanvas.transform.rotation = Camera.main.transform.rotation;
            }
        }

        #region Methods
        /// <summary>
        /// 创建体力条ui
        /// </summary>
        private void CreateStaminaUI()
        {
            //1.一个空物体生成canvas
            GameObject canvasGO = new GameObject("staminaCanvas");
            //把空物体获得的组件给画布
            staminaCanvas = canvasGO.AddComponent<Canvas>();
            //画布模式，显示在最上面
            staminaCanvas.renderMode = RenderMode.WorldSpace;
            //数字大后渲染
            staminaCanvas.sortingOrder = 100; 

            //2.添加缩放和交互
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            //scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            //scaler.matchWidthOrHeight = 0.5f;

            canvasGO.AddComponent<GraphicRaycaster>();
            staminaCanvasGroup = canvasGO.AddComponent<CanvasGroup>();
            //设置位置
            canvasGO.transform.SetParent(playerStamina.transform, false);

            //3.创建背景圆环
           // backgroundRing = CreateRingImage(canvasGO.transform,"BackgroundRing",backgroundColor);
           
            //4.创建前景圆环
            fillRing = CreateRingImage(canvasGO.transform, "FillRing", highStaminaColor);
            //类型是填充
            fillRing.type = Image.Type.Filled;
            //填充方式是360度
            fillRing.fillMethod = Image.FillMethod.Radial360;
            //填充起点是顶部
            fillRing.fillOrigin = (int)Image.Origin360.Top;
            //填充方向是逆时针
            fillRing.fillClockwise = false;
            //初始填充量是1，满的
            fillRing.fillAmount = 1f;

            //设置位置
            SetRingPosition();
        }
        /// <summary>
        /// 设置圆环固定位置,在角色旁边
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void SetRingPosition()
        {
            RectTransform canvasRect = staminaCanvas.GetComponent<RectTransform>();
            //位置在角色右侧
            canvasRect.localPosition = new Vector3(0.8f, 1.5f, 0f);
            //大小
            canvasRect.localScale = Vector3.one * 0.005f;
        }
        /// <summary>
        /// 创建圆环图片
        /// </summary>
        /// <param name="taransform"></param>
        /// <param name="name"></param>
        /// <param name="color"></param>
        /// <returns></returns>
        private Image CreateRingImage(Transform parent, string name, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent,false);

            Image img = go.AddComponent<Image>();
            img.sprite = ringSprite;
            img.color = color;
            //拉伸
            img.preserveAspect = true;

            RectTransform rect = img.rectTransform;
            rect.sizeDelta = new Vector2(ringSize, ringSize);
            //rect.anchorMin = Vector2.zero;
            //rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            //rect.anchoredPosition = Vector2.zero;

            return img;
        }

       

        /// <summary>
        /// 根据体力占比返回对应的颜色
        /// </summary>
        /// <param name="ratio"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Color GetStaminaColor(float ratio)
        {
            if(ratio <= lowThresholds)
            {
                return lowStaminaColor;
            }
            if(ratio <= midThresholds)
            {
                return midStaminaColor;
            }
            else
            {
                return highStaminaColor;
            }
        }
        #endregion
    }
}
