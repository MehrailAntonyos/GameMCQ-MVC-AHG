//using Microsoft.AspNetCore.Mvc;

//namespace GameMCQ_MVC_AHG.Controllers
//{
//    public class GameGroup1Controller : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace GameMCQ_MVC_AHG.Controllers
{
    public class GameGroup1Controller : Controller
    {
        private readonly List<(string Question, List<string> Answers, int CorrectIndex)> _questions =
        new()
        {
            ("أين ذُكر ديماس تلميذ بولس الرسول لأول مرة؟",
                new List<string> { "رسالة كولوسي", "رسالة رومية", "رسالة تيموثاوس الثانية" }, 0),

            ("أين ذُكر مثل الوزنات؟",
                new List<string> { "متى ٢٥", "مرقس ١٢", "لوقا ١٥" }, 0),

            ("ما هو أصغر أسفار الكتاب المقدس؟",
                new List<string> { "عوبيديا", "فليمون", "حنّة" }, 0),

            ("من هو قائد أول أفواج عودة سبي بابل؟",
                new List<string> { "زربابل", "نحميا", "عزرا" }, 0),

            ("من هو الملك الذي في عهده انقسمت مملكة بني إسرائيل؟",
                new List<string> { "رحبعام بن سليمان", "يربعام", "آخاب" }, 0),

            ("من أي ولد من أولاد نوح وُلد إبراهيم؟",
                new List<string> { "من سام", "من حام", "من يافث" }, 0),

            ("من هو القائد الذي قتلته دبورة في سفر القضاة؟",
                new List<string> { "سيسرا", "ياقين", "باراق" }, 0),

            ("من هما الشخصان الوحيدان اللذان خرجا من مصر ودخلا أرض الموعد؟",
                new List<string> { "يشوع وكالب", "موسى وهارون", "هارون وألعازار" }, 0),

            ("من هو الملك الذي أكل العشب كالثيران وطال شعره مثل النسور وأظافره مثل الطيور؟",
                new List<string> { "الملك نبوخذ نصر", "الملك شاول", "الملك سنحاريب" }, 0),

            ("من هو الشخص الذي قال: \"عظمي قد لصق بجلدي ولحمي ونجوت بجلد أسناني\"؟",
                new List<string> { "أيوب الصديق", "إرميا النبي", "يونان النبي" }, 0)
        };

        public IActionResult Start()
        {
            // Reset session data
            HttpContext.Session.SetInt32("Score", 0);
            HttpContext.Session.SetInt32("Index", 0);
            return RedirectToAction("Question");
        }

        [HttpGet]
        public IActionResult Question()
        {
            int? index = HttpContext.Session.GetInt32("Index");
            if (index == null || index >= _questions.Count)
                return RedirectToAction("Result1");

            var q = _questions[index.Value];
            ViewBag.Question = q.Question;
            ViewBag.Answers = q.Answers;
            ViewBag.QuestionIndex = index.Value;
            return View();
        }

        [HttpPost]
        public IActionResult SubmitAnswer(int answerIndex)
        {
            int? index = HttpContext.Session.GetInt32("Index");
            int? score = HttpContext.Session.GetInt32("Score");

            if (index == null) return RedirectToAction("Start");

            var correctAnswer = _questions[index.Value].CorrectIndex;

            if (answerIndex == correctAnswer)
                score += 10;

            // Move to next question
            index++;

            HttpContext.Session.SetInt32("Score", score.Value);
            HttpContext.Session.SetInt32("Index", index.Value);

            // If finished, show result
            if (index >= _questions.Count)
                return RedirectToAction("Result1");

            return RedirectToAction("Question");
        }

        public IActionResult Result()
        {
            int score = HttpContext.Session.GetInt32("Score") ?? 0;
            ViewBag.Score = score;
            ViewBag.Total = _questions.Count * 10;
            return View();
        }
    }
}

