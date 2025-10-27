using HospitalMS_Demo.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalMS_Demo.Controllers
{
    public class GameController : Controller
    {
        private static readonly List<(string Question, List<string> Answers, int CorrectIndex)> Questions = new()
        {
            ("أين ذُكر ديماس تلميذ بولس الرسول لأول مرة؟", new List<string> { "رسالة كولوسي", "رسالة رومية", "رسالة تيموثاوس الثانية" }, 0),
            ("أين ذُكر مثل الوزنات؟", new List<string> { "متى ٢٥", "مرقس ١٢", "لوقا ١٥" }, 0),
            ("ما هو أصغر أسفار الكتاب المقدس؟", new List<string> { "عوبيديا", "فليمون", "حنّة" }, 0),
            ("من هو قائد أول أفواج عودة سبي بابل؟", new List<string> { "زربابل", "نحميا", "عزرا" }, 0),
            ("من هو الملك الذي في عهده انقسمت مملكة بني إسرائيل؟", new List<string> { "رحبعام بن سليمان", "يربعام", "آخاب" }, 0)
        };

        // 🟢 STEP 1: Select Team
        [HttpGet]
        public IActionResult SelectTeam()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SelectTeam(string teamName)
        {
            HttpContext.Session.SetString("TeamName", teamName);
            return RedirectToAction("Start");
        }

        // 🟢 Start the game
        public IActionResult Start()
        {
            HttpContext.Session.SetInt32("CurrentQuestion", 0);
            HttpContext.Session.SetInt32("Score", 0);
            return RedirectToAction("Question");
        }

        [HttpGet]
        public IActionResult Question()
        {
            int? currentIndex = HttpContext.Session.GetInt32("CurrentQuestion");
            if (currentIndex == null || currentIndex >= Questions.Count)
                return RedirectToAction("Result");

            var q = Questions[currentIndex.Value];
            ViewBag.Question = q.Question;
            ViewBag.Answers = q.Answers;
            ViewBag.Index = currentIndex.Value + 1;
            ViewBag.Total = Questions.Count;
            return View();
        }

        [HttpPost]
        public IActionResult SubmitAnswer(int answerIndex)
        {
            int currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
            int score = HttpContext.Session.GetInt32("Score") ?? 0;
            var correctIndex = Questions[currentIndex].CorrectIndex;

            bool isCorrect = (answerIndex == correctIndex);
            int pointsEarned = isCorrect ? 10 : 0;
            score += pointsEarned;

            HttpContext.Session.SetInt32("LastPoints", pointsEarned);
            HttpContext.Session.SetString("IsCorrect", isCorrect.ToString());
            HttpContext.Session.SetInt32("Score", score);
            HttpContext.Session.SetInt32("CurrentQuestion", currentIndex + 1);

            return RedirectToAction("Feedback");
        }

        [HttpGet]
        public IActionResult Feedback()
        {
            bool isCorrect = bool.Parse(HttpContext.Session.GetString("IsCorrect") ?? "false");
            int points = HttpContext.Session.GetInt32("LastPoints") ?? 0;
            int totalScore = HttpContext.Session.GetInt32("Score") ?? 0;
            int currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;

            ViewBag.IsCorrect = isCorrect;
            ViewBag.Points = points;
            ViewBag.Score = totalScore;
            ViewBag.HasNext = currentIndex < Questions.Count;
            ViewBag.CurrentIndex = currentIndex;

            return View();
        }

        [HttpPost]
        public IActionResult NextQuestion()
        {
            int? currentIndex = HttpContext.Session.GetInt32("CurrentQuestion");
            if (currentIndex == null || currentIndex >= Questions.Count)
                return RedirectToAction("Result");

            return RedirectToAction("Question");
        }

        public IActionResult Result()
        {
            int score = HttpContext.Session.GetInt32("Score") ?? 0;
            string teamName = HttpContext.Session.GetString("TeamName") ?? "Unknown";

            // 🟢 Add team points at the end
            GameModel.AddPoints(teamName, score);

            int total = Questions.Count * 10;
            ViewBag.Score = score;
            ViewBag.Total = total;
            ViewBag.Team = teamName;

            return View();
        }

        public IActionResult Leaderboard()
        {
            var leaderboard = GameModel.GetLeaderboard();
            return View(leaderboard);
        }

        public IActionResult ResetLeaderboard()
        {
            GameModel.ResetLeaderboard();
            return RedirectToAction("Leaderboard");
        }
        
        // private static readonly List<(string Question, List<string> Answers, int CorrectIndex)> Questions = new()
        // {
        //     ("أين ذُكر ديماس تلميذ بولس الرسول لأول مرة؟", new List<string> { "رسالة كولوسي", "رسالة رومية", "رسالة تيموثاوس الثانية" }, 0),
        //     ("أين ذُكر مثل الوزنات؟", new List<string> { "متى ٢٥", "مرقس ١٢", "لوقا ١٥" }, 0),
        //     ("ما هو أصغر أسفار الكتاب المقدس؟", new List<string> { "عوبيديا", "فليمون", "حنّة" }, 0),
        //     ("من هو قائد أول أفواج عودة سبي بابل؟", new List<string> { "زربابل", "نحميا", "عزرا" }, 0),
        //     ("من هو الملك الذي في عهده انقسمت مملكة بني إسرائيل؟", new List<string> { "رحبعام بن سليمان", "يربعام", "آخاب" }, 0),
        //     ("من أي ولد من أولاد نوح وُلد إبراهيم؟", new List<string> { "من سام", "من حام", "من يافث" }, 0),
        //     ("من هو القائد الذي قتلته دبورة في سفر القضاة؟", new List<string> { "سيسرا", "ياقين", "باراق" }, 0),
        //     ("من هما الشخصان الوحيدان اللذان خرجا من مصر ودخلا أرض الموعد؟", new List<string> { "يشوع وكالب", "موسى وهارون", "هارون وألعازار" }, 0),
        //     ("من هو الملك الذي أكل العشب كالثيران وطال شعره مثل النسور وأظافره مثل الطيور؟", new List<string> { "الملك نبوخذ نصر", "الملك شاول", "الملك سنحاريب" }, 0),
        //     ("من هو الشخص الذي قال: \"عظمي قد لصق بجلدي ولحمي ونجوت بجلد أسناني\"؟", new List<string> { "أيوب الصديق", "إرميا النبي", "يونان النبي" }, 0)
        // };

        // public IActionResult Start()
        // {
        //     HttpContext.Session.SetInt32("CurrentQuestion", 0);
        //     HttpContext.Session.SetInt32("Score", 0);
        //     return RedirectToAction("Question");
        // }

        // [HttpGet]
        // public IActionResult Question()
        // {
        //     int? currentIndex = HttpContext.Session.GetInt32("CurrentQuestion");
        //     if (currentIndex == null || currentIndex >= Questions.Count)
        //         return RedirectToAction("Result");

        //     var q = Questions[currentIndex.Value];
        //     ViewBag.Question = q.Question;
        //     ViewBag.Answers = q.Answers;
        //     ViewBag.Index = currentIndex.Value + 1;
        //     ViewBag.Total = Questions.Count;
        //     return View();
        // }

        // [HttpPost]
        // public IActionResult SubmitAnswer(int answerIndex)
        // {
        //     int currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
        //     int score = HttpContext.Session.GetInt32("Score") ?? 0;
        //     var correctIndex = Questions[currentIndex].CorrectIndex;

        //     bool isCorrect = (answerIndex == correctIndex);
        //     int pointsEarned = isCorrect ? 10 : 0;
        //     score += pointsEarned;

        //     // Save score and correctness for feedback
        //     HttpContext.Session.SetInt32("LastPoints", pointsEarned);
        //     HttpContext.Session.SetString("IsCorrect", isCorrect.ToString());
        //     HttpContext.Session.SetInt32("Score", score);
        //     HttpContext.Session.SetInt32("CurrentQuestion", currentIndex + 1);

        //     return RedirectToAction("Feedback");
        // }

        // [HttpGet]
        // public IActionResult Feedback()
        // {
        //     bool isCorrect = bool.Parse(HttpContext.Session.GetString("IsCorrect") ?? "false");
        //     int points = HttpContext.Session.GetInt32("LastPoints") ?? 0;
        //     int totalScore = HttpContext.Session.GetInt32("Score") ?? 0;
        //     int currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;

        //     ViewBag.IsCorrect = isCorrect;
        //     ViewBag.Points = points;
        //     ViewBag.Score = totalScore;
        //     ViewBag.HasNext = currentIndex < Questions.Count;
        //     ViewBag.CurrentIndex = currentIndex;

        //     return View();
        // }

        // [HttpPost]
        // public IActionResult NextQuestion()
        // {
        //     int? currentIndex = HttpContext.Session.GetInt32("CurrentQuestion");
        //     if (currentIndex == null || currentIndex >= Questions.Count)
        //         return RedirectToAction("Result");

        //     return RedirectToAction("Question");
        // }

        // public IActionResult Result()
        // {
        //     int score = HttpContext.Session.GetInt32("Score") ?? 0;
        //     int total = Questions.Count * 10;
        //     ViewBag.Score = score;
        //     ViewBag.Total = total;
        //     return View();
        // }

        // //// 🧠 All questions with answers and correct index
        // //private static readonly List<(string Question, List<string> Answers, int CorrectIndex)> Questions = new()
        // //{
        // //    ("أين ذُكر ديماس تلميذ بولس الرسول لأول مرة؟", new List<string> { "رسالة كولوسي", "رسالة رومية", "رسالة تيموثاوس الثانية" }, 0),
        // //    ("أين ذُكر مثل الوزنات؟", new List<string> { "متى ٢٥", "مرقس ١٢", "لوقا ١٥" }, 0),
        // //    ("ما هو أصغر أسفار الكتاب المقدس؟", new List<string> { "عوبيديا", "فليمون", "حنّة" }, 0),
        // //    ("من هو قائد أول أفواج عودة سبي بابل؟", new List<string> { "زربابل", "نحميا", "عزرا" }, 0),
        // //    ("من هو الملك الذي في عهده انقسمت مملكة بني إسرائيل؟", new List<string> { "رحبعام بن سليمان", "يربعام", "آخاب" }, 0),
        // //    ("من أي ولد من أولاد نوح وُلد إبراهيم؟", new List<string> { "من سام", "من حام", "من يافث" }, 0),
        // //    ("من هو القائد الذي قتلته دبورة في سفر القضاة؟", new List<string> { "سيسرا", "ياقين", "باراق" }, 0),
        // //    ("من هما الشخصان الوحيدان اللذان خرجا من مصر ودخلا أرض الموعد؟", new List<string> { "يشوع وكالب", "موسى وهارون", "هارون وألعازار" }, 0),
        // //    ("من هو الملك الذي أكل العشب كالثيران وطال شعره مثل النسور وأظافره مثل الطيور؟", new List<string> { "الملك نبوخذ نصر", "الملك شاول", "الملك سنحاريب" }, 0),
        // //    ("من هو الشخص الذي قال: \"عظمي قد لصق بجلدي ولحمي ونجوت بجلد أسناني\"؟", new List<string> { "أيوب الصديق", "إرميا النبي", "يونان النبي" }, 0)
        // //};

        // //// Start the game
        // //public IActionResult Start()
        // //{
        // //    HttpContext.Session.SetInt32("CurrentQuestion", 0);
        // //    HttpContext.Session.SetInt32("Score", 0);
        // //    return RedirectToAction("Question");
        // //}

        // //[HttpGet]
        // //public IActionResult Question()
        // //{
        // //    int? currentIndex = HttpContext.Session.GetInt32("CurrentQuestion");
        // //    if (currentIndex == null || currentIndex >= Questions.Count)
        // //        return RedirectToAction("Result");

        // //    var q = Questions[currentIndex.Value];
        // //    ViewBag.Question = q.Question;
        // //    ViewBag.Answers = q.Answers;
        // //    ViewBag.Index = currentIndex.Value + 1;
        // //    ViewBag.Total = Questions.Count;
        // //    return View();
        // //}

        // //[HttpPost]
        // //public IActionResult SubmitAnswer(int answerIndex)
        // //{
        // //    int currentIndex = HttpContext.Session.GetInt32("CurrentQuestion") ?? 0;
        // //    int score = HttpContext.Session.GetInt32("Score") ?? 0;

        // //    var correct = Questions[currentIndex].CorrectIndex;

        // //    if (answerIndex == correct)
        // //        score += 10;

        // //    currentIndex++;
        // //    HttpContext.Session.SetInt32("CurrentQuestion", currentIndex);
        // //    HttpContext.Session.SetInt32("Score", score);

        // //    if (currentIndex >= Questions.Count)
        // //        return RedirectToAction("Result");

        // //    return RedirectToAction("Question");
        // //}

        // //public IActionResult Result()
        // //{
        // //    int score = HttpContext.Session.GetInt32("Score") ?? 0;
        // //    int total = Questions.Count * 10;
        // //    ViewBag.Score = score;
        // //    ViewBag.Total = total;
        // //    return View();


        // //}
        // ////// Display trivia game page
        // ////public IActionResult Index()
        // ////{
        // ////    return View("Index");
        // ////}


        // ////public IActionResult Group1()
        // ////{
        // ////    return View("Group1");
        // ////}


        // ////// Submit answer and save points
        // ////[HttpPost]
        // ////public IActionResult SubmitAnswerImage(int points)
        // ////{
        // ////    // Save points to leaderboard
        // ////    GameModel.SavePoints(points);

        // ////    //// Return the updated leaderboard as a response (could be JSON or redirect)
        // ////    //return RedirectToAction("ResultImage");

        // ////    // Redirect to Result view with points as query parameter
        // ////    return RedirectToAction("Result", new { points = points });
        // ////}

        // ////[HttpPost]
        // //////public IActionResult SubmitAnswer(int points)
        // //////{
        // //////    // Redirect to Result view with points as query parameter
        // //////    return RedirectToAction("Result", new { points = points });
        // //////}

        // ////[HttpGet]
        // ////public IActionResult Result(int points)
        // ////{
        // ////    // Pass points to the view
        // ////    ViewBag.Points = points;
        // ////    return View();
        // ////}






        // ////// Submit answer and save points
        // ////[HttpPost]
        // ////public IActionResult SubmitAnswer(int points)
        // ////{
        // ////    // Save points to leaderboard
        // ////    GameModel.SavePoints(points);

        // ////    // Return the updated leaderboard as a response (could be JSON or redirect)
        // ////    return RedirectToAction("Leaderboard");
        // ////}

        // ////// Display the leaderboard
        // ////public IActionResult Leaderboard()
        // ////{
        // ////    var leaderboard = GameModel.GetLeaderboard();
        // ////    return View(leaderboard);
        // ////}

        // ////// Optionally, you can reset the leaderboard
        // ////public IActionResult ResetLeaderboard()
        // ////{
        // ////    GameModel.ResetLeaderboard();
        // ////    return RedirectToAction("Leaderboard");
        // ////}
    }
}
