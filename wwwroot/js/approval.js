(() => {
    "use strict";
    const root = document.getElementById("approval");
    if (!root) return;
    const el = id => document.getElementById(id);
    const token = document.querySelector('#complete-approval input[name="__RequestVerificationToken"]').value;
    const prefix = new URL(root.dataset.api, window.location.origin);
    const documentId = { loai: root.dataset.kind, id: Number(root.dataset.id) };
    let emailSession, timer;
    function message(text, error = false) {
        el("verification-message").textContent = text;
        el("verification-message").className = "alert " + (error ? "alert-danger" : "alert-success");
    }
    async function post(action, data) {
        const response = await fetch(new URL(action, prefix), {
            method: "POST", credentials: "same-origin", redirect: "error",
            headers: { "Content-Type": "application/json", "X-CSRF-TOKEN": token },
            body: JSON.stringify(data)
        });
        const result = await response.json().catch(() => ({}));
        if (!response.ok) throw new Error(result.loi || "Không thực hiện được yêu cầu. Hãy tải lại trang và thử lại.");
        return result;
    }
    async function run(button, work) {
        button.disabled = true;
        try { await work(); }
        catch (error) {
            message(error.name === "NotAllowedError" ? "Bạn đã hủy hoặc thiết bị chưa sẵn sàng. Bạn có thể xác nhận bằng mật khẩu website hoặc dùng mã email." : error.message, true);
        } finally { button.disabled = false; }
    }
    function decode(value) {
        const padded = value.replace(/-/g, "+").replace(/_/g, "/");
        return Uint8Array.from(atob(padded.padEnd(Math.ceil(padded.length / 4) * 4, "=")), c => c.charCodeAt(0));
    }
    function encode(value) {
        return btoa(String.fromCharCode(...new Uint8Array(value))).replace(/\+/g, "-").replace(/\//g, "_").replace(/=+$/g, "");
    }
    function credentialJson(credential) {
        const response = { clientDataJSON: encode(credential.response.clientDataJSON) };
        if (credential.response.attestationObject) {
            response.attestationObject = encode(credential.response.attestationObject);
            response.transports = credential.response.getTransports?.() || [];
        } else {
            response.authenticatorData = encode(credential.response.authenticatorData);
            response.signature = encode(credential.response.signature);
            response.userHandle = credential.response.userHandle ? encode(credential.response.userHandle) : null;
        }
        return { id: credential.id, rawId: encode(credential.rawId), type: credential.type,
            response, clientExtensionResults: credential.getClientExtensionResults() };
    }
    function complete(id) {
        el("approval-proof").value = id;
        el("complete-approval").requestSubmit();
    }
    el("password-verification")?.addEventListener("submit", event => {
        event.preventDefault();
        run(el("verify-password"), async () => {
            const password = el("approval-password").value;
            try {
                if (!password) throw new Error("Vui lòng nhập mật khẩu tài khoản website.");
                const result = await post("XacNhanMatKhau", { ...documentId, matKhau: password });
                complete(result.phienId);
            } finally { el("approval-password").value = ""; }
        });
    });
    el("register-passkey").addEventListener("click", event => run(event.currentTarget, async () => {
        if (!window.PublicKeyCredential || !window.isSecureContext) throw new Error("Trình duyệt hoặc địa chỉ hiện tại chưa hỗ trợ passkey. Hãy dùng mật khẩu website hoặc mã email.");
        const password = el("device-password").value;
        try {
            const start = await post("DangKyTuyChon", { matKhau: password });
            const options = start.options;
            options.challenge = decode(options.challenge);
            options.user.id = decode(options.user.id);
            options.excludeCredentials = (options.excludeCredentials || []).map(x => ({ ...x, id: decode(x.id) }));
            const credential = await navigator.credentials.create({ publicKey: options });
            await post("DangKyHoanTat", { phienId: start.phienId, credential: credentialJson(credential) });
            root.dataset.hasPasskey = "true";
            el("device-enrollment").open = false;
            message("Đã đăng ký passkey. Bạn có thể xác thực bằng vân tay, khuôn mặt hoặc phương thức mở khóa của thiết bị.");
        } finally { el("device-password").value = ""; }
    }));
    el("verify-passkey").addEventListener("click", event => run(event.currentTarget, async () => {
        if (root.dataset.hasPasskey !== "true") {
            el("device-enrollment").open = true;
            el("device-password").focus();
            throw new Error("Hãy đăng ký thiết bị trước, hoặc dùng mật khẩu website hay mã email để duyệt.");
        }
        const start = await post("TuyChonPasskey", documentId);
        const options = start.options;
        options.challenge = decode(options.challenge);
        options.allowCredentials = (options.allowCredentials || []).map(x => ({ ...x, id: decode(x.id) }));
        const credential = await navigator.credentials.get({ publicKey: options });
        const result = await post("KiemTraPasskey", { ...documentId, phienId: start.phienId, credential: credentialJson(credential) });
        complete(result.phienId);
    }));
    el("send-email").addEventListener("click", event => run(event.currentTarget, async () => {
        const start = await post("GuiEmail", documentId);
        emailSession = start.phienId;
        el("email-verification").classList.remove("d-none");
        el("email-code").value = "";
        el("email-code").focus();
        message(root.dataset.mailLocal === "true" ? "Đã lưu thư xác thực vào hộp thư kiểm thử cục bộ." : "Đã gửi mã xác thực đến " + start.email + ".");
        clearInterval(timer);
        const expires = Date.now() + start.hieuLucGiay * 1000;
        timer = setInterval(() => {
            const seconds = Math.max(0, Math.ceil((expires - Date.now()) / 1000));
            el("otp-expiry").textContent = seconds ? "Mã còn hiệu lực " + Math.floor(seconds / 60) + ":" + String(seconds % 60).padStart(2, "0") : "Mã đã hết hạn. Vui lòng yêu cầu mã mới.";
            if (!seconds) clearInterval(timer);
        }, 1000);
    }));
    el("verify-email").addEventListener("click", event => run(event.currentTarget, async () => {
        const code = el("email-code").value.trim();
        if (!/^\d{6}$/.test(code)) throw new Error("Vui lòng nhập đủ 6 chữ số của mã xác thực.");
        const result = await post("KiemTraEmail", { ...documentId, phienId: emailSession, ma: code });
        complete(result.phienId);
    }));
    (async () => {
        if (!window.isSecureContext || !window.PublicKeyCredential) {
            el("device-note").textContent = !window.isSecureContext
                ? "Passkey cần HTTPS khi mở trên điện thoại. Bạn vẫn có thể xác nhận bằng mật khẩu website hoặc mã email."
                : "Trình duyệt này chưa hỗ trợ passkey. Bạn có thể dùng mật khẩu website hoặc mã email.";
            el("verify-passkey").disabled = true;
            el("register-passkey").disabled = true;
            return;
        }
        const platformAvailable = typeof PublicKeyCredential.isUserVerifyingPlatformAuthenticatorAvailable === "function" &&
            await PublicKeyCredential.isUserVerifyingPlatformAuthenticatorAvailable().catch(() => false);
        if (!platformAvailable) el("device-note").textContent = "Bạn có thể chọn passkey từ điện thoại hoặc khóa bảo mật trong hộp thoại trình duyệt. Máy tính chưa có Windows Hello vẫn có thể dùng thiết bị khác khi trình duyệt hỗ trợ.";
    })();
})();
