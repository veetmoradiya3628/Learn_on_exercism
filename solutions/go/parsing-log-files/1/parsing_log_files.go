package parsinglogfiles

import "regexp"

var (
	logPrefixRe = regexp.MustCompile(`^\[(?:TRC|DBG|INF|WRN|ERR|FTL)\]`)
	splitRe     = regexp.MustCompile(`<[~*=-]*>`)
	passwordRe  = regexp.MustCompile(`(?i)^(?:[^"]*"[^"]*")*[^"]*"[^"]*password[^"]*"`)
	endOfLineRe = regexp.MustCompile(`end-of-line\d+`)
	userRe      = regexp.MustCompile(`\bUser\s+(\S+)`)
)

func IsValidLine(text string) bool {
	return logPrefixRe.MatchString(text)
}

func SplitLogLine(text string) []string {
	return splitRe.Split(text, -1)
}

func CountQuotedPasswords(lines []string) int {
	count := 0
	for _, line := range lines {
		if passwordRe.MatchString(line) {
			count++
		}
	}
	return count
}

func RemoveEndOfLineText(text string) string {
	return endOfLineRe.ReplaceAllString(text, "")
}

func TagWithUserName(lines []string) []string {
	result := make([]string, len(lines))
	for i, line := range lines {
		if matches := userRe.FindStringSubmatch(line); len(matches) > 1 {
			result[i] = "[USR] " + matches[1] + " " + line
		} else {
			result[i] = line
		}
	}
	return result
}