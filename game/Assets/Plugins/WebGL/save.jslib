// Tells the website next door which endings this browser has reached, so that it can fill in the evaluation report.
mergeInto(LibraryManager.library, { SamWarm: function (p) { try { window.samWarm(p) } catch (e) {} },
  SamSave: function (s) { try { localStorage.setItem("make-no-mistakes", UTF8ToString(s)) } catch (e) {} } });
