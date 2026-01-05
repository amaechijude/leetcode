from typing import Tuple


class Solution:
    def longestPalindrome(self, s: str) -> str:
        size = len(s)

        if size == 0:
            return ""

        res = ""
        max_len = 1

        for i in range(size):
            for j in range(i, size):
                # check if the substring is palindrome and update max len
                is_p, word = self.is_palindrome(s, i, j)
                ws = len(word)
                if is_p and ws > max_len:
                    max_len = ws
                    res = word

        return res

    def is_palindrome(self, word: str, low: int, high: int) -> Tuple[bool, str]:
        res = True

        while low < high:
            if word[low] != word[high]:
                res = False
                break

            low += 1
            high -= 1

        return (res, word)


def is_pal(w: str) -> bool:
    low = 0
    h = len(w) - 1

    r = True
    while low < h:
        if w[low] != w[h]:
            r = False
            break

        low += 1
        h -= 1

    return r


if __name__ == "__main__":
    s = "racecar"
    print(is_pal(s))
