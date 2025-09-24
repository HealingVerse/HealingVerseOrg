using System;
using Firebase;
using Firebase.Auth;

public static class AuthErrorMapper
{
    public static string FromException(Exception ex, string context = "")
    {
        // ---- 로그인 실패는 전부 합쳐서 처리 ----
        if (context == "login")
        {
            // 네트워크/비활성 계정만 별도 관리하고, 나머지는 전부 합친 문구
            var inner = (ex as AggregateException)?.InnerException ?? ex;
            if (inner is FirebaseException fex)
            {
                var msg = (fex.Message ?? "").ToLowerInvariant();
                if (msg.Contains("network") || msg.Contains("network request failed"))
                    return "네트워크 문제로 실패했어요. 연결 상태를 확인해 주세요.";
                if (msg.Contains("user disabled"))
                    return "해당 계정은 비활성화되어 있어요. 관리자에게 문의해 주세요.";
            }
            return "아이디 또는 비밀번호가 올바르지 않습니다.";
        }

        // ---- 회원가입 등 다른 맥락은 기존 분기 유지 ----
        var innerEx = (ex as AggregateException)?.InnerException ?? ex;
        if (innerEx is FirebaseException fex2)
        {
            int raw = fex2.ErrorCode;
            AuthError code;
            try { code = (AuthError)raw; } catch { code = 0; }

            switch (code)
            {
                case AuthError.InvalidEmail:         return "아이디 형식이 올바르지 않아요.";
                case AuthError.EmailAlreadyInUse:    return "이미 가입된 아이디이에요.";
                case AuthError.WeakPassword:         return "비밀번호가 너무 쉬워요. 6자 이상으로 설정해 주세요.";
                case AuthError.UserDisabled:         return "해당 계정은 비활성화되어 있어요. 관리자에게 문의해 주세요.";
                case AuthError.OperationNotAllowed:  return "이 로그인 방식이 비활성화되어 있어요. 콘솔 설정을 확인해 주세요.";
                case AuthError.NetworkRequestFailed: return "네트워크 문제로 실패했어요. 연결 상태를 확인해 주세요.";
                default:                             return "문제가 발생했어요. 잠시 후 다시 시도해 주세요.";
            }
        }
        return "예상치 못한 오류가 발생했어요. 잠시 후 다시 시도해 주세요.";
    }
}