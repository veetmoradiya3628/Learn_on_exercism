#include "trinary.h"

namespace trinary {

    int to_decimal(const std::string& str) {
        int decimal = 0;

        for (char ch : str) {
            if (ch < '0' || ch > '2') {
                return 0;
            }
            decimal = decimal * 3 + (ch - '0');
        }
        return decimal;
    }
}  // namespace trinary
