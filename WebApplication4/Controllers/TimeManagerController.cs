using Microsoft.AspNetCore.Mvc;

namespace WebApplication4.Controllers
{
    [Route("timemanager")]
    public class TimeManagerController : Controller
    {
        [HttpGet("")]
        public IActionResult Index()
        {
            return Content("Ласкаво просимо до Time Manager! Додайте /me до URL, щоб побачити години.");
        }
        [HttpGet("me")]
        public IActionResult Me()
        {
            int hoursPerDay = 24;
            return Content($"Кількість годин на день: {hoursPerDay}");
        }
        [HttpGet("aboutme")]
        public IActionResult AboutMe()
        {
            return Content("Про мене: Я розробник, який ефективно керує своїм часом.");
        }

        [HttpGet("contactme")]
        public IActionResult ContactMe()
        {
            return Content("Контакти: telegram @my_time_manager_bot");
        }

        [HttpGet("viewname")]
        public IActionResult ViewName()
        {
            return Content("Ім'я: Олександр");
        }
        [HttpGet("viewlastname")]
        public IActionResult ViewLastName()
        {
            return Content("Прізвище: Шевченко");
        }

        [HttpGet("plan")]
        public IActionResult Plan(string activity, string time)
        {
            if (string.IsNullOrWhiteSpace(activity) || string.IsNullOrWhiteSpace(time))
            {
                return BadRequest("Помилка: Параметри 'activity' (дія) та 'time' (час) є обов'язковими і не можуть бути порожніми!");
            }

            return Content($"План успішно створено! Дія: {activity}. Виділений час: {time}.");
        }
    }
}
