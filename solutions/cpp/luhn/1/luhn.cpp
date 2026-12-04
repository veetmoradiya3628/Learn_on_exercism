#include "luhn.h"

namespace luhn {

    bool valid(const std::string& number) {
        int sum = 0;
        int digit_count = 0;
    
        for (auto it = number.rbegin(); it != number.rend(); ++it) {
            unsigned char ch = static_cast<unsigned char>(*it);
            if (ch == ' ') {
                continue;
            }
            if (!std::isdigit(ch)) {
                return false;
            }
            int digit = ch - '0';
            if (digit_count % 2 == 1) {
                digit *= 2;
                if (digit > 9) {
                    digit -= 9;
                }
            }
            sum += digit;
            ++digit_count;
        }
        return digit_count > 1 && (sum % 10 == 0);
    }
}  // namespace luhn
