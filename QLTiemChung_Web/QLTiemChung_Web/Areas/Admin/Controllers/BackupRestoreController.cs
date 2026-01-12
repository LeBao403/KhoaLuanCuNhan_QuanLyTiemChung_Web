using QLTiemChung_Web.DBContext;
using System;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Admin.Controllers
{
    public class BackupRestoreController : BaseAdminController
    {
        private readonly BackupRestoreDB db = new BackupRestoreDB();

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.BackupPath = @"D:\Backups\QL_TiemChung_FULL.bak";
            ViewBag.LastRestore = db.GetLastRestoreTime();
            var lastBackup = db.GetLastFullBackupTime();
            ViewBag.LastBackup = lastBackup;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Backup()
        {
            string msg;
            bool ok = db.BackupFull(out msg);

            if (ok)
                TempData["SuccessMessage"] = msg;
            else
                TempData["ErrorMessage"] = msg;

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Restore()
        {
            string msg;
            bool ok = db.RestoreFull(out msg);

            if (ok)
                TempData["SuccessMessage"] = msg;
            else
                TempData["ErrorMessage"] = msg;

            return RedirectToAction("Index");
        }
    }
}
