public static class Triangle
{
    private static bool isValid(double A, double B, double C){
        return A + B >= C && A + C >= B && B + C >= A && A > 0 && B > 0 && C > 0;
    }
    public static bool IsScalene(double side1, double side2, double side3)
    {
        if(isValid(side1, side2, side3)){
            return side1 != side2 && side2 != side3 && side1 != side3;
        }
        return false;
    }

    public static bool IsIsosceles(double side1, double side2, double side3) 
    {
        if(isValid(side1, side2, side3)){
            return (side1 == side2 || side1 == side3 || side2 == side3);
        }
        return false;
    }

    public static bool IsEquilateral(double side1, double side2, double side3) 
    {
        if(isValid(side1, side2, side3)){
            return side1 == side2 && side2 == side3 && side1 == side3;
        }
        return false;
    }
}