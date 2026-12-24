class Number {
  static isArmstrong(n) {
    var p = 0
    var digits = []
    var tmp = n
    while (tmp > 0) {
      p = p+1
      digits.add(tmp%10)
      tmp = (tmp/10).floor
    }

    var N = 0
    for (d in digits) {
      N = N + d.pow(p)
    }
    System.print("n is %(n) and we found %(N)")
    return n == N
  }
}