(() => {
    "use strict";

    const state = {
        uiLang: "ru",
        i18n: {},
        tracks: [],
        allLessons: [],
        filteredLessons: [],
        selectedTrack: "all",
        currentLesson: null,

        os: "windows",
        layout: "100",
        numpad: true,
        kbMode: "en",
        charMap: {},

        cursor: 0,
        startedAt: null,
        finishedAt: null,
        timerHandle: null,
        totalKeystrokes: 0,
        correctKeystrokes: 0,
        errorCount: 0,
        hadErrorAtIndex: new Set(),
        weakSymbols: new Map(),
        isFinished: false
    };

    const IGNORED_KEYS = new Set(["Shift", "Control", "Alt", "Meta", "CapsLock", "AltGraph", "OS"]);
    const keyboardCache = new Map();
    const keyEls = new Map();
    let activeTargets = [];

    const $ = (id) => document.getElementById(id);
    const elMenuToggle = $("menu-toggle");
    const elDrawer = $("settings-drawer");
    const elUiLangToggle = $("ui-lang-toggle");
    const elTrackFilter = $("track-filter");
    const elLessonSelect = $("lesson-select");
    const elOsToggle = $("os-toggle");
    const elLayoutToggle = $("layout-toggle");
    const elNumpadToggle = $("numpad-toggle");
    const elStage = $("typing-stage");
    const elCode = $("code-display");
    const elProgress = $("progress-bar-fill");
    const elWeakList = $("weak-symbols-list");
    const elKb = $("keyboard-container");
    const elWpm = $("metric-wpm");
    const elAcc = $("metric-accuracy");
    const elTimer = $("metric-timer");
    const elModal = $("summary-modal");

    // --- Localization ---
    function t(key, fallback = "") {
        return state.i18n[state.uiLang]?.strings?.[key] ?? fallback;
    }

    function applyUiLanguage() {
        document.documentElement.lang = state.uiLang === "kz" ? "kk" : "ru";
        document.title = t("appTitle", "KeyMaster");
        document.querySelectorAll("[data-i18n]").forEach(el => {
            const val = t(el.dataset.i18n);
            if (val) el.textContent = val;
        });

        // Update localized track tab labels
        state.tracks.forEach(tr => {
            const btn = elTrackFilter.querySelector(`[data-track="${tr.trackId}"]`);
            if (btn) btn.textContent = state.uiLang === "kz" ? tr.labelKz : tr.labelRu;
        });

        populateLessonSelect();
        if (state.currentLesson) elLessonSelect.value = state.currentLesson.id;
        renderWeakSymbols(elWeakList);
    }

    // --- Drawer ---
    function setDrawerOpen(open) {
        elDrawer.classList.toggle("hidden", !open);
        elMenuToggle.setAttribute("aria-expanded", String(open));
    }

    elMenuToggle.addEventListener("click", (e) => {
        e.stopPropagation();
        elMenuToggle.blur();
        setDrawerOpen(elDrawer.classList.contains("hidden"));
    });

    document.addEventListener("click", (e) => {
        if (!elDrawer.classList.contains("hidden") && !elDrawer.contains(e.target) && !elMenuToggle.contains(e.target)) {
            setDrawerOpen(false);
        }
    });

    // --- Keyboard Rendering via C# /api/keyboard ---
    async function loadAndRenderKeyboard() {
        const key = `${state.kbMode}:${state.os}`;
        let data = keyboardCache.get(key);
        if (!data) {
            const res = await fetch(`/api/keyboard?mode=${encodeURIComponent(state.kbMode)}&os=${encodeURIComponent(state.os)}`);
            data = await res.json();
            keyboardCache.set(key, data);
        }

        state.charMap = data.charMap || {};
        elKb.innerHTML = "";
        keyEls.clear();
        activeTargets = [];

        const makeKey = (k) => {
            const div = document.createElement("div");
            div.className = "key";
            if (k.isModifier) div.classList.add("mod");
            if (k.isFunction) div.classList.add("fn-key");
            if (!k.shift) div.classList.add("single-label");
            if (k.extraClass) div.classList.add(k.extraClass);
            div.dataset.code = k.code;
            div.style.setProperty("--w", k.width || 1);

            if (k.shift) {
                const s = document.createElement("span");
                s.className = "key-shift-label";
                s.textContent = k.shift;
                div.appendChild(s);
            }
            const m = document.createElement("span");
            m.className = "key-main-label";
            m.textContent = k.main;
            div.appendChild(m);

            keyEls.set(k.code, div);
            return div;
        };

        // Main block
        const mainBlock = document.createElement("div");
        mainBlock.className = "kb-block main-block";

        const fRow = document.createElement("div");
        fRow.className = "kb-row kb-f-row";
        data.functionRow.forEach((k, idx) => {
            fRow.appendChild(makeKey(k));
            if (idx === 0) {
                const sp = document.createElement("div"); sp.className = "kb-spacer"; fRow.appendChild(sp);
            } else if (idx === 4 || idx === 8) {
                const sp = document.createElement("div"); sp.className = "kb-spacer-sm"; fRow.appendChild(sp);
            }
        });
        mainBlock.appendChild(fRow);

        data.mainRows.forEach(rowKeys => {
            const row = document.createElement("div");
            row.className = "kb-row";
            rowKeys.forEach(k => row.appendChild(makeKey(k)));
            mainBlock.appendChild(row);
        });
        elKb.appendChild(mainBlock);

        // Nav block
        const navBlock = document.createElement("div");
        navBlock.className = "kb-block nav-block";
        const buildNavRow = (keys, cls = "kb-row") => {
            const r = document.createElement("div");
            r.className = cls;
            keys.forEach(k => r.appendChild(makeKey(k)));
            return r;
        };
        navBlock.appendChild(buildNavRow(data.navTopRow, "kb-row kb-f-row"));
        navBlock.appendChild(buildNavRow(data.navUpperRow));
        navBlock.appendChild(buildNavRow(data.navLowerRow));

        const spacer = document.createElement("div");
        spacer.className = "nav-arrows-spacer";
        navBlock.appendChild(spacer);

        const arrowTop = document.createElement("div");
        arrowTop.className = "kb-row";
        const e1 = document.createElement("div"); e1.className = "key-empty";
        const e2 = document.createElement("div"); e2.className = "key-empty";
        arrowTop.appendChild(e1);
        data.arrowTopRow.forEach(k => arrowTop.appendChild(makeKey(k)));
        arrowTop.appendChild(e2);
        navBlock.appendChild(arrowTop);
        navBlock.appendChild(buildNavRow(data.arrowBottomRow));
        elKb.appendChild(navBlock);

        // NumPad block
        const numBlock = document.createElement("div");
        numBlock.className = "kb-block numpad-block";
        const numGrid = document.createElement("div");
        numGrid.className = "numpad-grid";
        data.numpadKeys.forEach(k => numGrid.appendChild(makeKey(k)));
        numBlock.appendChild(numGrid);
        elKb.appendChild(numBlock);

        applyKeyboardVisibility();
        highlightTargetKeys();
    }

    function applyKeyboardVisibility() {
        elKb.classList.toggle("hide-fn", state.layout === "60");
        elKb.classList.toggle("hide-nav", state.layout === "60");
        elKb.classList.toggle("hide-numpad", !state.numpad);
    }

    function highlightTargetKeys() {
        for (const el of activeTargets) el.classList.remove("target", "target-shift");
        activeTargets = [];
        if (!state.currentLesson || state.isFinished) return;

        const ch = state.currentLesson.text[state.cursor];
        const desc = ch !== undefined ? state.charMap[ch] : null;
        if (!desc) return;

        const mainEl = keyEls.get(desc.code);
        if (mainEl) {
            mainEl.classList.add("target");
            activeTargets.push(mainEl);
        }
        if (desc.shift) {
            const shiftEl = keyEls.get(desc.shiftSide);
            if (shiftEl) {
                shiftEl.classList.add("target-shift");
                activeTargets.push(shiftEl);
            }
        }
        if (state.numpad && desc.numpadCode) {
            const npEl = keyEls.get(desc.numpadCode);
            if (npEl) {
                npEl.classList.add("target");
                activeTargets.push(npEl);
            }
        }
    }

    function flashKey(code, cls) {
        const el = keyEls.get(code);
        if (!el) return;
        el.classList.remove("hit-correct", "hit-wrong");
        void el.offsetWidth;
        el.classList.add(cls);
        setTimeout(() => el.classList.remove(cls), 160);
    }

    // --- Lessons ---
    function getLessonTitle(lesson) {
        return state.uiLang === "kz" ? lesson.titleKz : lesson.titleRu;
    }

    function populateLessonSelect() {
        elLessonSelect.innerHTML = "";
        if (state.selectedTrack === "all") {
            state.filteredLessons = [...state.allLessons];
            state.tracks.forEach(tr => {
                const grp = document.createElement("optgroup");
                grp.label = state.uiLang === "kz" ? tr.labelKz : tr.labelRu;
                tr.lessons.forEach(l => {
                    const opt = document.createElement("option");
                    opt.value = l.id;
                    opt.textContent = getLessonTitle(l);
                    grp.appendChild(opt);
                });
                elLessonSelect.appendChild(grp);
            });
        } else {
            const tr = state.tracks.find(x => x.trackId === state.selectedTrack);
            state.filteredLessons = tr ? tr.lessons.map(l => ({ ...l, trackId: tr.trackId })) : [];
            state.filteredLessons.forEach(l => {
                const opt = document.createElement("option");
                opt.value = l.id;
                opt.textContent = getLessonTitle(l);
                elLessonSelect.appendChild(opt);
            });
        }
    }

    async function selectLesson(lessonId) {
        const found = state.allLessons.find(l => l.id === lessonId) || state.filteredLessons[0];
        if (!found) return;
        state.currentLesson = found;
        elLessonSelect.value = found.id;

        const targetMode = found.keyboardMode || "en";
        if (state.kbMode !== targetMode || keyEls.size === 0) {
            state.kbMode = targetMode;
            await loadAndRenderKeyboard();
        }
        resetSession();
    }

    // --- Typing Logic ---
    function resetSession() {
        clearInterval(state.timerHandle);
        state.timerHandle = null;
        state.cursor = 0;
        state.startedAt = null;
        state.finishedAt = null;
        state.totalKeystrokes = 0;
        state.correctKeystrokes = 0;
        state.errorCount = 0;
        state.hadErrorAtIndex.clear();
        state.weakSymbols.clear();
        state.isFinished = false;

        elModal.classList.add("hidden");
        renderCodeText();
        renderWeakSymbols(elWeakList);
        updateMetrics();
        highlightTargetKeys();
        elStage.focus();
    }

    function renderCodeText() {
        elCode.innerHTML = "";
        if (!state.currentLesson) return;
        const frag = document.createDocumentFragment();
        const text = state.currentLesson.text;
        for (let i = 0; i < text.length; i++) {
            const span = document.createElement("span");
            span.className = i === 0 ? "char current" : "char pending";
            if (text[i] === " ") span.classList.add("space-char");
            span.textContent = text[i];
            frag.appendChild(span);
        }
        elCode.appendChild(frag);
    }

    function elapsedSec() {
        return state.startedAt ? Math.max(0, ((state.finishedAt || performance.now()) - state.startedAt) / 1000) : 0;
    }

    function calcWpm() {
        const s = elapsedSec();
        return s < 0.5 || state.correctKeystrokes === 0 ? 0 : Math.round((state.correctKeystrokes / 5) / (s / 60));
    }

    function calcAcc() {
        if (state.totalKeystrokes === 0) return 100;
        return Math.max(0, Math.round(((state.totalKeystrokes - state.errorCount) / state.totalKeystrokes) * 100));
    }

    function fmtTime(sec) {
        const s = Math.floor(sec);
        return `${String(Math.floor(s / 60)).padStart(2, "0")}:${String(s % 60).padStart(2, "0")}`;
    }

    function updateMetrics() {
        const len = state.currentLesson ? state.currentLesson.text.length : 1;
        elWpm.textContent = String(calcWpm());
        elAcc.textContent = `${calcAcc()}%`;
        elTimer.textContent = fmtTime(elapsedSec());
        elProgress.style.width = `${Math.round((state.cursor / len) * 100)}%`;
    }

    function renderWeakSymbols(container, listOverride = null) {
        container.innerHTML = "";
        const items = listOverride || Array.from(state.weakSymbols.entries())
            .sort((a, b) => b[1] - a[1])
            .slice(0, 12)
            .map(([ch, count]) => ({
                symbol: ch === " " ? "SPACE" : ch === "\n" ? "ENTER" : ch === "\t" ? "TAB" : ch,
                count
            }));

        if (items.length === 0) {
            const empty = document.createElement("span");
            empty.className = "weak-empty";
            empty.textContent = t("weakEmpty", "Пока нет");
            container.appendChild(empty);
            return;
        }

        items.forEach(({ symbol, count }) => {
            const chip = document.createElement("span");
            chip.className = "weak-chip";
            const s = document.createElement("span");
            s.textContent = symbol;
            const c = document.createElement("span");
            c.className = "weak-count";
            c.textContent = `×${count}`;
            chip.append(s, c);
            container.appendChild(chip);
        });
    }

    async function finishLesson() {
        state.isFinished = true;
        state.finishedAt = performance.now();
        clearInterval(state.timerHandle);
        state.timerHandle = null;
        updateMetrics();
        highlightTargetKeys();

        let evalData = null;
        try {
            const res = await fetch("/api/sessions/evaluate", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    lessonId: state.currentLesson.id,
                    language: state.currentLesson.language,
                    totalKeystrokes: state.totalKeystrokes,
                    correctKeystrokes: state.correctKeystrokes,
                    errorCount: state.errorCount,
                    elapsedSeconds: elapsedSec(),
                    weakSymbols: Object.fromEntries(state.weakSymbols)
                })
            });
            if (res.ok) evalData = await res.json();
        } catch (err) {
            console.warn("Локальный расчёт итогов:", err);
        }

        $("summary-heading").textContent = evalData
            ? (state.uiLang === "kz" ? evalData.gradeKz : evalData.gradeRu)
            : t("greatJob", "Отличная работа!");
        $("summary-lesson-name").textContent = `${state.currentLesson.language} — ${getLessonTitle(state.currentLesson)}`;
        $("summary-wpm").textContent = String(evalData ? evalData.wpm : calcWpm());
        $("summary-accuracy").textContent = `${evalData ? evalData.accuracy : calcAcc()}%`;
        $("summary-time").textContent = evalData ? evalData.formattedTime : fmtTime(elapsedSec());
        $("summary-errors").textContent = String(evalData ? evalData.errorCount : state.errorCount);
        renderWeakSymbols($("summary-weak-list"), evalData?.topWeakSymbols || null);

        elModal.classList.remove("hidden");
    }

    function advanceCursor(count = 1) {
        const spans = elCode.children;
        for (let i = 0; i < count; i++) {
            const prev = spans[state.cursor];
            if (prev) {
                prev.classList.remove("current", "wrong-flash");
                prev.classList.add(state.hadErrorAtIndex.has(state.cursor) ? "had-error" : "correct");
            }
            state.cursor++;
        }
        if (state.cursor >= state.currentLesson.text.length) {
            finishLesson();
            return;
        }
        const next = spans[state.cursor];
        if (next) {
            next.classList.remove("pending");
            next.classList.add("current");
        }
        updateMetrics();
        highlightTargetKeys();
    }

    function recordError(expectedChar, code) {
        state.totalKeystrokes++;
        state.errorCount++;
        state.hadErrorAtIndex.add(state.cursor);
        state.weakSymbols.set(expectedChar, (state.weakSymbols.get(expectedChar) || 0) + 1);

        flashKey(code, "hit-wrong");
        const cur = elCode.children[state.cursor];
        if (cur) {
            cur.classList.remove("wrong-flash");
            void cur.offsetWidth;
            cur.classList.add("wrong-flash");
        }
        elStage.classList.remove("error-shake");
        void elStage.offsetWidth;
        elStage.classList.add("error-shake");

        renderWeakSymbols(elWeakList);
        updateMetrics();
    }

    // --- Input Events ---
    window.addEventListener("keydown", (e) => {
        if (e.key === "Escape" && !elDrawer.classList.contains("hidden")) {
            setDrawerOpen(false);
            return;
        }
        if (!state.currentLesson || state.isFinished || document.activeElement === elLessonSelect) return;
        if ((e.ctrlKey || e.metaKey) && !IGNORED_KEYS.has(e.key)) return;

        if (e.key === "'" || e.key === "/" || e.key === "Tab" || e.key === " " || e.key === "Backspace") {
            e.preventDefault();
        }

        if (IGNORED_KEYS.has(e.key)) {
            const el = keyEls.get(e.code);
            if (el) el.classList.add("modifier-held");
            return;
        }
        if (e.key.length > 1 && e.key !== "Enter" && e.key !== "Tab") return;

        if (state.startedAt === null) {
            state.startedAt = performance.now();
            state.timerHandle = setInterval(updateMetrics, 150);
        }

        const text = state.currentLesson.text;
        const expected = text[state.cursor];

        if (e.key === "Tab") {
            if (expected === "\t") {
                state.totalKeystrokes++; state.correctKeystrokes++;
                flashKey("Tab", "hit-correct");
                advanceCursor(1);
            } else if (text.slice(state.cursor, state.cursor + 4) === "    ") {
                state.totalKeystrokes += 4; state.correctKeystrokes += 4;
                flashKey("Tab", "hit-correct");
                advanceCursor(4);
            } else {
                recordError(expected, "Tab");
            }
            return;
        }

        const typed = e.key === "Enter" ? "\n" : e.key;
        if (typed === expected) {
            state.totalKeystrokes++;
            state.correctKeystrokes++;
            flashKey(e.code, "hit-correct");
            advanceCursor(1);
        } else {
            recordError(expected, e.code);
        }
    });

    window.addEventListener("keyup", (e) => {
        if (IGNORED_KEYS.has(e.key)) {
            const el = keyEls.get(e.code);
            if (el) el.classList.remove("modifier-held");
        }
    });

    window.addEventListener("blur", () => {
        keyEls.forEach(el => el.classList.remove("modifier-held"));
    });

    // --- UI Listeners ---
    const setActive = (root, attr, val) => {
        root.querySelectorAll(".pill").forEach(b => b.classList.toggle("active", b.dataset[attr] === val));
    };

    elUiLangToggle.addEventListener("click", (e) => {
        const btn = e.target.closest(".pill");
        if (!btn) return;
        btn.blur();
        state.uiLang = btn.dataset.lang;
        setActive(elUiLangToggle, "lang", state.uiLang);
        applyUiLanguage();
    });

    elTrackFilter.addEventListener("click", (e) => {
        const btn = e.target.closest(".pill");
        if (!btn) return;
        btn.blur();
        state.selectedTrack = btn.dataset.track;
        setActive(elTrackFilter, "track", state.selectedTrack);
        populateLessonSelect();
        if (state.filteredLessons.length > 0) selectLesson(state.filteredLessons[0].id);
    });

    elLessonSelect.addEventListener("change", (e) => {
        selectLesson(e.target.value);
        elLessonSelect.blur();
    });

    elOsToggle.addEventListener("click", (e) => {
        const btn = e.target.closest(".pill");
        if (!btn) return;
        btn.blur();
        state.os = btn.dataset.os;
        setActive(elOsToggle, "os", state.os);
        loadAndRenderKeyboard();
    });

    elLayoutToggle.addEventListener("click", (e) => {
        const btn = e.target.closest(".pill");
        if (!btn) return;
        btn.blur();
        state.layout = btn.dataset.layout;
        setActive(elLayoutToggle, "layout", state.layout);
        state.numpad = state.layout === "100";
        setActive(elNumpadToggle, "numpad", state.numpad ? "on" : "off");
        applyKeyboardVisibility();
        highlightTargetKeys();
    });

    elNumpadToggle.addEventListener("click", (e) => {
        const btn = e.target.closest(".pill");
        if (!btn) return;
        btn.blur();
        state.numpad = btn.dataset.numpad === "on";
        setActive(elNumpadToggle, "numpad", state.numpad ? "on" : "off");
        applyKeyboardVisibility();
        highlightTargetKeys();
    });

    $("btn-restart-inline").addEventListener("click", (e) => { e.currentTarget.blur(); resetSession(); });
    $("btn-retry").addEventListener("click", (e) => { e.currentTarget.blur(); resetSession(); });
    $("btn-next").addEventListener("click", (e) => {
        e.currentTarget.blur();
        const list = state.filteredLessons.length > 0 ? state.filteredLessons : state.allLessons;
        const idx = list.findIndex(l => l.id === state.currentLesson?.id);
        const next = list[(idx + 1) % list.length];
        if (next) selectLesson(next.id);
    });

    elStage.addEventListener("click", () => elStage.focus());
    elStage.addEventListener("focus", () => elStage.classList.add("focused"));
    elStage.addEventListener("blur", () => elStage.classList.remove("focused"));

    // --- Bootstrap ---
    async function init() {
        const [i18nRes, lessonsRes] = await Promise.all([
            fetch("/api/i18n"),
            fetch("/api/lessons")
        ]);
        state.i18n = await i18nRes.json();
        state.tracks = await lessonsRes.json();
        state.allLessons = state.tracks.flatMap(tr => tr.lessons.map(l => ({ ...l, trackId: tr.trackId })));
        applyUiLanguage();
        if (state.filteredLessons.length > 0) {
            await selectLesson(state.filteredLessons[0].id);
        }
    }

    init();
})();
