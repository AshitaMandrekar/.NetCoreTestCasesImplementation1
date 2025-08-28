namespace CRUDTest
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrange
            MyMath mm = new MyMath();
            int input1 = 15, input2 = 5;
            int expected = 20;

            //Act
           
            int actual = mm.Add(input1, input2);
            //Assert
            Assert.Equal(expected, actual);
        }
    }
}