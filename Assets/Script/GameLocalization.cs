using System;
using System.Collections.Generic;

public enum GameLanguage
{
    English = 0,
    Russian = 1,
    Kazakh = 2
}

public static class GameLocalization
{
    public static event Action LanguageChanged;

    private static readonly Dictionary<string, (string English, string Russian, string Kazakh)> Text =
        new Dictionary<string, (string, string, string)>
        {
            ["start"] = ("Start", "Играть", "Ойнау"),
            ["settings"] = ("Settings", "Настройки", "Баптаулар"),
            ["help"] = ("How to play", "Как играть", "Қалай ойнау керек"),
            ["quit"] = ("Quit", "Выход", "Шығу"),
            ["levels"] = ("LEVELS", "УРОВНИ", "ДЕҢГЕЙЛЕР"),
            ["level_1"] = ("Level 1", "Уровень 1", "1-деңгей"),
            ["level_2"] = ("Level 2", "Уровень 2", "2-деңгей"),
            ["level_3"] = ("Level 3", "Уровень 3", "3-деңгей"),
            ["level_4"] = ("Level 4", "Уровень 4", "4-деңгей"),
            ["back"] = ("BACK", "НАЗАД", "АРТҚА"),
            ["language"] = ("LANGUAGE", "ЯЗЫК", "ТІЛ"),
            ["fullscreen"] = ("Fullscreen", "Полный экран", "Толық экран"),
            ["music"] = ("Music", "Музыка", "Музыка"),
            ["sound_effects"] = ("SFX", "Звуки", "Дыбыстар"),
            ["name_label"] = ("Field name", "Имя игрока", "Ойыншы аты"),
            ["name_placeholder"] = ("Your name…", "Ваше имя…", "Атыңыз…"),
            ["reset_progress"] = ("Reset Progress", "Сбросить прогресс", "Прогресті өшіру"),
            ["reset_question"] = ("Reset progress?", "Сбросить прогресс?", "Прогресті өшіру керек пе?"),
            ["reset_warning"] = (
                "Levels 2–4 will be locked again.\nYour settings will stay unchanged.",
                "Уровни 2–4 снова заблокируются.\nНастройки сохранятся.",
                "2–4-деңгейлер қайта жабылады.\nБаптаулар сақталады."),
            ["cancel"] = ("Cancel", "Отмена", "Бас тарту"),
            ["reset"] = ("Reset", "Сбросить", "Өшіру"),
            ["paused"] = ("PAUSED", "ПАУЗА", "ҮЗІЛІС"),
            ["resume"] = ("RESUME", "ПРОДОЛЖИТЬ", "ЖАЛҒАСТЫРУ"),
            ["restart"] = ("RESTART", "ЗАНОВО", "ҚАЙТА БАСТАУ"),
            ["home"] = ("HOME", "В МЕНЮ", "МӘЗІРГЕ"),
            ["ad_heart"] = ("VIDEO · +1 HEART", "ВИДЕО · +1 СЕРДЦЕ", "БЕЙНЕ · +1 ЖҮРЕК"),
            ["privacy_policy"] = ("Privacy policy", "Конфиденциальность", "Құпиялық саясаты"),
            ["ad_privacy"] = ("Ad privacy", "Настройки рекламы", "Жарнама баптаулары"),
            ["victory"] = ("YOU WIN!", "ПОБЕДА!", "ЖЕҢІС!"),
            ["clear_time"] = ("Time", "Время", "Уақыт"),
            ["best_time"] = ("Best", "Рекорд", "Рекорд"),
            ["new_record"] = ("New record!", "Новый рекорд!", "Жаңа рекорд!"),
            ["back_to_main_menu"] = ("Back to main menu", "В главное меню", "Басты мәзірге"),
            ["next_level"] = ("Next Level", "Следующий уровень", "Келесі деңгей"),
            ["timer"] = ("Time: {0}", "Время: {0}", "Уақыт: {0}"),
            ["enter_portal"] = ("Enter the portal", "Войди в портал", "Порталға кір"),
            ["help_guide"] = (EnglishGuide, RussianGuide, KazakhGuide)
        };

    public static string Get(string key)
    {
        if (!Text.TryGetValue(key, out var translation))
            return key;

        var language = SaveManager.Instance?.Data?.language ?? GameLanguage.English;
        switch (language)
        {
            case GameLanguage.Russian:
                return translation.Russian;
            case GameLanguage.Kazakh:
                return translation.Kazakh;
            default:
                return translation.English;
        }
    }

    public static void SetLanguage(GameLanguage language)
    {
        if (!Enum.IsDefined(typeof(GameLanguage), language))
            return;

        var saveManager = SaveManager.Instance;
        if (saveManager == null || saveManager.Data == null || saveManager.Data.language == language)
            return;

        saveManager.Data.language = language;
        saveManager.SaveNow();
        LanguageChanged?.Invoke();
    }

    private const string EnglishGuide = @"<color=#8CE7FF><b>HOW TO PLAY</b></color>

Jump over traps, dodge enemies, and collect coins. Beat each level to unlock the next one.

<color=#8CE7FF><b>CONTROLS</b></color>

A / D or ← / → — Move left and right
Space — Jump
X — Shoot

On mobile, use the on-screen joystick and buttons.

<color=#8CE7FF><b>LEVEL OBJECTIVES</b></color>

<b>Level 1</b>
Collect all the coins and enter the portal.

<b>Level 2</b>
Collect all the coins or survive for 60 seconds, then enter the portal.

<b>Level 3</b>
Defeat the boss. Dodge its shots and fire back.

<b>Level 4</b>
Avoid enemies and traps, collect all the coins, and reach the portal.

Open the pause menu to take a break, restart the level, or return to the main menu.";

    private const string RussianGuide = @"<color=#8CE7FF><b>КАК ИГРАТЬ</b></color>

Перепрыгивай через ловушки, уклоняйся от врагов и собирай монеты. Каждый пройденный уровень открывает следующий.

<color=#8CE7FF><b>УПРАВЛЕНИЕ</b></color>

A / D или ← / → — движение влево и вправо
Пробел — прыжок
X — выстрел

На телефоне используй джойстик и кнопки на экране.

<color=#8CE7FF><b>ЦЕЛИ УРОВНЕЙ</b></color>

<b>Уровень 1</b>
Собери все монеты и войди в портал.

<b>Уровень 2</b>
Собери все монеты или продержись 60 секунд, затем войди в портал.

<b>Уровень 3</b>
Победи босса. Уклоняйся от его выстрелов и стреляй в ответ.

<b>Уровень 4</b>
Собери все монеты, обходя врагов и ловушки, и доберись до портала.

В меню паузы можно передохнуть, начать уровень заново или вернуться в главное меню.";

    private const string KazakhGuide = @"<color=#8CE7FF><b>ҚАЛАЙ ОЙНАУ КЕРЕК</b></color>

Тұзақтардан секіріп өт, жаулардан жалтарып, тиын жина. Келесі деңгейді ашу үшін осы деңгейді аяқта.

<color=#8CE7FF><b>БАСҚАРУ</b></color>

A / D немесе ← / → — солға және оңға жүру
Бос орын пернесі — секіру
X — ату

Телефонда экрандағы джойстик пен батырмаларды пайдалан.

<color=#8CE7FF><b>ДЕҢГЕЙ МАҚСАТТАРЫ</b></color>

<b>1-деңгей</b>
Барлық тиынды жинап, порталға кір.

<b>2-деңгей</b>
Барлық тиынды жина немесе 60 секунд шыда, содан кейін порталға кір.

<b>3-деңгей</b>
Бастықты жең. Оның оқтарынан жалтарып, жауап ретінде ат.

<b>4-деңгей</b>
Жаулар мен тұзақтардан айналып өт, барлық тиынды жинап, порталға жет.

Үзіліс мәзірінде демалуға, деңгейді қайта бастауға немесе басты мәзірге оралуға болады.";
}
